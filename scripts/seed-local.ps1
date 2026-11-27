param(
    [string]$EnvFile = '.env.local',
    [string]$ApiUrl = 'http://localhost:5080',
    [switch]$RequestAmwalPayment
)

$ErrorActionPreference = 'Stop'
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12

$root = Split-Path -Parent $PSScriptRoot
$envPath = Join-Path $root $EnvFile
if (-not (Test-Path $envPath)) {
    throw "Missing local environment file: $envPath"
}

function Get-DotEnv {
    param([string]$Path)
    $result = @{}
    foreach ($raw in Get-Content -LiteralPath $Path) {
        $line = $raw.Trim()
        if (-not $line -or $line.StartsWith('#')) { continue }
        $index = $line.IndexOf('=')
        if ($index -lt 1) { continue }
        $key = $line.Substring(0, $index).Trim()
        $value = $line.Substring($index + 1).Trim()
        if ($value.Length -ge 2 -and $value.StartsWith('"') -and $value.EndsWith('"')) {
            $value = $value.Substring(1, $value.Length - 2)
        }
        $result[$key] = $value
    }
    return $result
}

$envValues = Get-DotEnv -Path $envPath
if ($envValues.ContainsKey('APIBaseUrl') -and $envValues['APIBaseUrl']) {
    $ApiUrl = $envValues['APIBaseUrl']
}
$ApiUrl = $ApiUrl.TrimEnd('/')

function Unwrap($response) {
    if ($null -eq $response) { return $null }
    if ($response.PSObject.Properties.Name -contains 'data') { return $response.data }
    return $response
}

function Invoke-Api {
    param(
        [string]$Method = 'Get',
        [string]$Path,
        [object]$Body,
        [string]$Token,
        [hashtable]$ExtraHeaders
    )

    $headers = @{}
    if ($Token) { $headers['Authorization'] = "Bearer $Token" }
    if ($ExtraHeaders) {
        foreach ($key in $ExtraHeaders.Keys) { $headers[$key] = $ExtraHeaders[$key] }
    }

    $args = @{
        Method = $Method
        Uri = "$ApiUrl$Path"
        Headers = $headers
        ContentType = 'application/json'
    }
    if ($null -ne $Body) {
        $args['Body'] = ($Body | ConvertTo-Json -Depth 12)
    }

    try {
        return Invoke-RestMethod @args
    }
    catch {
        $status = $null
        if ($_.Exception.Response) { $status = [int]$_.Exception.Response.StatusCode }
        throw "API $Method $Path failed (HTTP $status): $($_.Exception.Message)"
    }
}

function Invoke-Multipart {
    param(
        [string]$Path,
        [string]$Token,
        [string[]]$Form
    )

    $args = @('-sS', '-X', 'POST', "$ApiUrl$Path")
    if ($Token) { $args += @('-H', "Authorization: Bearer $Token") }
    foreach ($field in $Form) { $args += @('-F', $field) }

    $raw = & curl.exe @args
    $code = $LASTEXITCODE
    if ($code -ne 0) { throw "curl failed with exit code $code for $Path" }

    try { return ($raw -join "`n" | ConvertFrom-Json) }
    catch { throw "Invalid JSON from $Path : $($raw -join ' ')" }
}

function Format-Decimal([decimal]$value) {
    return $value.ToString('0.00', [System.Globalization.CultureInfo]::InvariantCulture)
}

function Wait-ForApi {
    for ($i = 0; $i -lt 30; $i++) {
        try {
            $null = Invoke-Api -Method Get -Path '/api/product?PageIndex=1&PageSize=1'
            return
        }
        catch { Start-Sleep -Seconds 2 }
    }
    throw "API did not become ready at $ApiUrl"
}

function Ensure-User {
    param(
        [string]$EmailPrefix,
        [string]$PasswordPrefix,
        [string]$FirstName,
        [string]$Phone
    )

    $email = $envValues["${EmailPrefix}"]
    $password = $envValues["${PasswordPrefix}"]
    if (-not $email -or -not $password) { throw "Missing $EmailPrefix or $PasswordPrefix in $EnvFile" }

    try {
        $login = Invoke-Api -Method Post -Path '/api/auth/login' -Body @{
            emailOrPhone = $email
            password = $password
        }
        $auth = Unwrap $login
        if ($auth -and $auth.token -and $auth.user -and $auth.user.id) {
            return @{ User = $auth.user; Token = $auth.token }
        }
    }
    catch {
        # Registration is the expected first-run path.
    }

    $created = Invoke-Api -Method Post -Path '/api/auth/register' -Body @{
        firstName = $FirstName
        email = $email
        password = $password
        confirmPassword = $password
        phoneNumber = $Phone
    }
    $auth = Unwrap $created
    if (-not $auth -or -not $auth.user -or -not $auth.user.id) {
        throw "Registration did not return a user id for $email"
    }

    $login = Invoke-Api -Method Post -Path '/api/auth/login' -Body @{
        emailOrPhone = $email
        password = $password
    }
    $auth = Unwrap $login
    if (-not $auth -or -not $auth.token -or -not $auth.user) {
        throw "Login failed after registering $email"
    }
    return @{ User = $auth.user; Token = $auth.token }
}

Wait-ForApi
Write-Host "Seeding local store against $ApiUrl"

$customer = Ensure-User -EmailPrefix 'SEED_CUSTOMER_EMAIL' -PasswordPrefix 'SEED_CUSTOMER_PASSWORD' -FirstName 'Local Customer' -Phone '+96890000001'
$customerId = $customer.User.id
$customerToken = $customer.Token

$admin = Ensure-User -EmailPrefix 'SEED_ADMIN_EMAIL' -PasswordPrefix 'SEED_ADMIN_PASSWORD' -FirstName 'Local Admin' -Phone '+96890000002'
$adminId = $admin.User.id
$adminToken = $admin.Token

if ((Unwrap $admin.User).role -ne 1) {
    throw 'Bootstrap admin role was not applied. Check AdminBootstrap__Emails__0 in .env.local.'
}
Write-Host "Customer and admin identities ready."

# Role changes must not be possible through ordinary profile updates.
$null = Invoke-Api -Method Put -Path "/api/users/$customerId" -Token $customerToken -Body @{
    firstName = 'Local Customer'
    phoneNumber = '+96890000001'
    role = $true
}
$customerAfterUpdate = Unwrap (Invoke-Api -Method Get -Path "/api/users/$customerId" -Token $customerToken)
if ($customerAfterUpdate.role -ne 0) {
    throw 'Self-service profile update promoted a customer to Admin.'
}
Write-Host "Self-service role promotion blocked."

$user = Unwrap (Invoke-Api -Method Get -Path "/api/users/$customerId" -Token $customerToken)
if (-not $user.addresses -or $user.addresses.Count -eq 0) {
    $null = Invoke-Api -Method Post -Path "/api/users/$customerId/addresses" -Token $customerToken -Body @{
        phone = '+96890000001'
        governorate = 'Muscat'
        city = 'Muscat'
        street = 'Local Seed Street'
        country = 'عُمان'
        postalCode = '100'
        description = 'Local QA address'
        isDefault = $true
    }
}
$user = Unwrap (Invoke-Api -Method Get -Path "/api/users/$customerId" -Token $customerToken)
$addressId = @($user.addresses)[0].id
Write-Host "Shipping address ready."

$categories = @(
    @{ Slug = 'cctv'; Name = 'CCTV cameras'; NameAr = 'كاميرات المراقبة'; NameEn = 'CCTV cameras'; DescriptionAr = 'كاميرات للمنازل والمحلات'; DescriptionEn = 'Cameras for homes and shops'; Image = 'product-dome.jpg' },
    @{ Slug = 'nvr-dvr'; Name = 'Recorders'; NameAr = 'أجهزة التسجيل'; NameEn = 'Recorders'; DescriptionAr = 'مسجلات الفيديو'; DescriptionEn = 'Video recorders'; Image = 'product-nvr.jpg' },
    @{ Slug = 'accessories'; Name = 'Accessories'; NameAr = 'الملحقات'; NameEn = 'Accessories'; DescriptionAr = 'كابلات وملحقات التركيب'; DescriptionEn = 'Cables and installation accessories'; Image = 'product-cable.jpg' }
)

$categoryIds = @{}
foreach ($category in $categories) {
    try {
        $existing = Unwrap (Invoke-Api -Method Get -Path "/api/category/by-slug/$($category.Slug)")
    }
    catch { $existing = $null }

    if (-not $existing -or -not $existing.id) {
        $imagePath = Join-Path $root "public/images/$($category.Image)"
        $created = Invoke-Multipart -Path '/api/category' -Token $adminToken -Form @(
            "Name=$($category.Name)",
            "NameAr=$($category.NameAr)",
            "NameEn=$($category.NameEn)",
            "Slug=$($category.Slug)",
            "Description=$($category.DescriptionEn)",
            "DescriptionAr=$($category.DescriptionAr)",
            "DescriptionEn=$($category.DescriptionEn)",
            "Image=@$imagePath"
        )
        $existing = Unwrap $created
    }
    $categoryIds[$category.Slug] = $existing.id
}
Write-Host "Categories ready: $($categoryIds.Count)"

$products = @(
    @{
        Slug = 'dome-indoor-4mp'; Name = 'Indoor dome camera 4 MP'; NameAr = 'كاميرا قبّة داخلية 4 ميجابكسل'; NameEn = 'Indoor dome camera 4 MP'
        Category = 'cctv'; Price = '0.300'; Image = 'product-dome.jpg'
        SpecName = 'Resolution'; SpecValue = '4 MP'; SpecUnit = 'MP'
    },
    @{
        Slug = 'nvr-8-channel'; Name = '8-channel network video recorder'; NameAr = 'مسجل شبكي 8 قنوات'; NameEn = '8-channel network video recorder'
        Category = 'nvr-dvr'; Price = '0.250'; Image = 'product-nvr.jpg'
        SpecName = 'Channels'; SpecValue = '8'; SpecUnit = ''
    },
    @{
        Slug = 'installation-cable-kit'; Name = 'Installation cable kit'; NameAr = 'طقم كابلات التركيب'; NameEn = 'Installation cable kit'
        Category = 'accessories'; Price = '0.100'; Image = 'product-cable.jpg'
        SpecName = 'Length'; SpecValue = '30'; SpecUnit = 'm'
    }
)

$productIds = @{}
foreach ($product in $products) {
    try {
        $existing = Unwrap (Invoke-Api -Method Get -Path "/api/product/by-slug/$($product.Slug)")
    }
    catch { $existing = $null }

    if (-not $existing -or -not $existing.id) {
        $imagePath = Join-Path $root "public/images/$($product.Image)"
        $form = @(
            "Name=$($product.Name)",
            "NameAr=$($product.NameAr)",
            "NameEn=$($product.NameEn)",
            "Slug=$($product.Slug)",
            "Description=$($product.NameEn)",
            "DescriptionAr=$($product.NameAr)",
            "DescriptionEn=$($product.NameEn)",
            "BasePrice=$($product.Price)",
            'StockQuantity=50',
            "CategoryId=$($categoryIds[$product.Category])",
            "Images=@$imagePath",
            "Specifications[0].Name=$($product.SpecName)",
            "Specifications[0].Value=$($product.SpecValue)",
            "Specifications[0].Unit=$($product.SpecUnit)",
            'Specifications[0].DisplayOrder=1'
        )
        $existing = Unwrap (Invoke-Multipart -Path '/api/product' -Token $adminToken -Form $form)
    }
    $productIds[$product.Slug] = $existing.id
}
Write-Host "Products ready: $($productIds.Count)"

$homeCategories = @(Unwrap (Invoke-Api -Method Get -Path '/api/category/mainWithProducts/4'))
$featuredProduct = @($homeCategories | ForEach-Object { $_.products } | Where-Object { $_ } | Select-Object -First 1)[0]
if (-not $featuredProduct -or -not $featuredProduct.nameAr -or -not $featuredProduct.slug -or -not $featuredProduct.categorySlug) {
    throw 'mainWithProducts returned a featured product without Arabic name and canonical slugs.'
}
Write-Host "Bilingual featured catalogue data ready."

$null = Invoke-Api -Method Post -Path '/api/cart/items' -Token $customerToken -Body @{
    productId = $productIds['dome-indoor-4mp']
    quantity = 1
}

$wishlistProductId = $productIds['nvr-8-channel']
$wishlistPath = "/api/wishlists/user/$customerId/products/$wishlistProductId"
try {
    $alreadySaved = Unwrap (Invoke-Api -Method Get -Path $wishlistPath -Token $customerToken)
}
catch { $alreadySaved = $false }
if ($alreadySaved -ne $true) {
    $null = Invoke-Api -Method Post -Path $wishlistPath -Token $customerToken
}
Write-Host "Cart and wishlist ready."

function New-Order {
    param([string]$ProductSlug, [int]$Quantity, [int]$PaymentMethod, [decimal]$UnitPrice)
    return Unwrap (Invoke-Api -Method Post -Path '/api/orders' -Token $customerToken -Body @{
        userId = $customerId
        shippingAddressId = $addressId
        orderItems = @(@{
            productId = $productIds[$ProductSlug]
            quantity = $Quantity
            unitPrice = $UnitPrice
        })
        discountCode = $null
        paymentMethod = $PaymentMethod
    } -ExtraHeaders @{ 'Idempotency-Key' = [guid]::NewGuid().ToString('N') })
}

# Intentionally send a false client-side price to prove the server uses catalogue prices.
$cardOrder = New-Order -ProductSlug 'dome-indoor-4mp' -Quantity 2 -PaymentMethod 5 -UnitPrice 999
$transferOrder = New-Order -ProductSlug 'nvr-8-channel' -Quantity 1 -PaymentMethod 1 -UnitPrice 999

if ([math]::Abs([decimal]$cardOrder.totalAmount - 0.60) -gt 0.001) {
    throw "Card order used a client-supplied price: $($cardOrder.totalAmount)"
}
if ([math]::Abs([decimal]$transferOrder.totalAmount - 0.25) -gt 0.001) {
    throw "Transfer order used a client-supplied price: $($transferOrder.totalAmount)"
}
Write-Host "Orders ready with server-authoritative totals: $($cardOrder.orderNumber)=$($cardOrder.totalAmount), $($transferOrder.orderNumber)=$($transferOrder.totalAmount)"

$wallets = @(Unwrap (Invoke-Api -Method Get -Path '/api/directtransfer/wallets/active'))
if ($wallets.Count -eq 0) {
    $wallet = Unwrap (Invoke-Api -Method Post -Path '/api/directtransfer/wallets' -Token $adminToken -Body @{
        name = 'Local QA wallet'
        address = 'OM00 0000 0000 0000 0000 0000'
        isActive = $true
    })
    $walletId = $wallet.id
}
else { $walletId = $wallets[0].id }

$existingProofs = @(Unwrap (Invoke-Api -Method Get -Path "/api/directtransfer/order/$($transferOrder.id)" -Token $customerToken))
if ($existingProofs.Count -eq 0 -or -not $existingProofs[0].id) {
    $proofImage = Join-Path $root 'public/images/product-cable.jpg'
    $submitResponse = Invoke-Multipart -Path '/api/directtransfer/submit' -Token $customerToken -Form @(
        "OrderId=$($transferOrder.id)",
        "WalletId=$($walletId)",
        "Amount=$(Format-Decimal ([decimal]$transferOrder.totalAmount))",
        'CustomerNotes=Local QA proof',
        "proofImage=@$proofImage"
    )
    $proof = Unwrap $submitResponse
    if (-not $proof -or -not $proof.id) {
        throw "Direct-transfer proof submission failed: $($submitResponse.message)"
    }
    $proofId = $proof.id
}
else { $proofId = $existingProofs[0].id }

$verifyResponse = Invoke-Api -Method Post -Path '/api/directtransfer/verify' -Token $adminToken -Body @{
    proofId = $proofId
    isApproved = $true
    adminNotes = 'Local QA approval'
}
if ($verifyResponse.success -eq $false) {
    throw "Direct-transfer proof verification failed: $($verifyResponse.message)"
}
Write-Host "Direct-transfer proof approved."

$state = [ordered]@{
    apiUrl = $ApiUrl
    customerId = $customerId
    adminId = $adminId
    addressId = $addressId
    categoryIds = $categoryIds
    productIds = $productIds
    cardOrderId = $cardOrder.id
    cardOrderNumber = $cardOrder.orderNumber
    cardOrderTotal = $cardOrder.totalAmount
    transferOrderId = $transferOrder.id
    transferOrderNumber = $transferOrder.orderNumber
    directTransferProofId = $proofId
}

if ($RequestAmwalPayment) {
    $payment = Invoke-Api -Method Post -Path '/api/payments/request' -Body @{
        cartId = [string]$cardOrder.id
        description = 'Local QA AmwalPay payment'
        amount = $cardOrder.totalAmount
        currency = 'OMR'
        callbackUrl = ''
        returnUrl = ''
    } -ExtraHeaders @{ 'Idempotency-Key' = [guid]::NewGuid().ToString('N') }
    $state['amwalRedirectUrl'] = $payment.redirectUrl
    $state['amwalMerchantReference'] = $payment.merchantReference
    Write-Host "AmwalPay checkout session created."
}

$artifactDir = Join-Path $root 'artifacts/local-qa'
if (-not (Test-Path $artifactDir)) { New-Item -ItemType Directory -Path $artifactDir -Force | Out-Null }
$statePath = Join-Path $artifactDir 'state.json'
$state | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $statePath -Encoding UTF8
Write-Host "Local QA state written to $statePath"
