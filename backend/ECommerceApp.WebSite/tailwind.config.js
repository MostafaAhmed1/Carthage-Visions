module.exports = {
  content: [
    './**/*.{razor,html,cshtml}',
  ],
  darkMode: 'class', // Enable class-based dark mode
  theme: {
    extend: {
      fontFamily: {
        heading: ['Cairo', 'sans-serif'],
        body: ['Tajawal', 'sans-serif'],
      },
      colors: {
        primary: '#2A5C3D',    // اللون الأخضر الرئيسي
        secondary: '#F5F5F5',  // اللون الرمادي الفاتح للخلفية
        accent: '#CC5500',     // اللون البرتقالي للتأكيد
        textDark: '#222222',   // لون النص الداكن
        textLight: '#FFFFFF',  // لون النص الفاتح
        border: '#E5E7EB',     // لون الحدود
        ink: '#1c1917',
        'ink-2': '#292524',
        'ink-3': '#44403c',
        ivory: '#fffdf8',
        sand: '#f7f5f0',
        'sand-deep': '#e7dfd2',
        brass: '#b9945d',
        'brass-soft': '#e8d9bd',
        'brass-deep': '#8a6a3c',
        green: '#2f7d5b',
        terracotta: '#a85c43',
      },
    },
  },
  plugins: [],
}
