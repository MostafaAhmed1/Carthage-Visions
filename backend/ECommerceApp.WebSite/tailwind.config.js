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
      },
    },
  },
  plugins: [],
}