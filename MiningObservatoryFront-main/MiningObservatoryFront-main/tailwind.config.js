/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{html,ts}",
    "./node_modules/flowbite/**/*.js" // add this line
  ],
  theme: {
    extend: {
      container: {
        center: true,
        padding: {
          DEFAULT: '1rem', // ستاندرد لأي حجم شاشة
          sm: '1rem',
          md: '1rem',
          lg: '1rem',
          xl: '1rem',
          '2xl': '1rem',
        },
        screens: {
          sm: '1024px',
          md: '1440px',
          lg: '1920px',
          xl: '2560px',
          '2xl': '3840px',
        },
      },

      colors: {
        customBlue: {
          light: 'var(--blue-primary-light)',    // Light shade
          primary: 'var(--blue-primary)',  // Main shade
          dark: 'var(--blue -primary-dark)',     // Dark shade
        },
        customOrange: {
          light: 'var(--orange-primary-light)',
          primary: 'var(--orange-primary)',
          dark: 'var(--orange-primary-dark)',
        },
        customGreen: {
          light: 'var(--green-primary-light)',
          primary: 'var(--green-primary)',
          dark: 'var(--green-primary-dark)',
        },
        customGray: {
          light: 'var(--gray-primary-light)',
          primary: 'var(--gray-primary-primary)',
          dark: 'var(--gray-primary-dark)',
        },
        clight: 'var(--light)',
        cdark: 'var(--dark)',


      },
      keyframes: {
        fadeInLeft: {
          from: { opacity: '0', transform: 'translateX(-100%)' },
          to: { opacity: '1', transform: 'translateX(0)' },
        },
        fadeOutLeft: {
          from: { opacity: '1', transform: 'translateX(0)' },
          to: { opacity: '0', transform: 'translateX(-100%)' },
        },
      },
      animation: {
        fadeInLeft: 'fadeInLeft 1s ease-in-out',
        fadeOutLeft: 'fadeOutLeft 1s ease-in-out',
      },
      textOrientation: {
        'sideways-right': 'sideways-right',
        'sideways': 'sideways',
        'upright': 'upright',
      },

    },
  },
  plugins: [
    function ({ addUtilities }) {
      addUtilities({
        '.text-sideways-right': {
          'writing-mode': 'vertical-rl',
          'text-orientation': 'sideways-right',
        },
        '.text-upright': {
          'writing-mode': 'vertical-rl',
          'text-orientation': 'upright',
        },
        '.text-sideways': {
          'writing-mode': 'vertical-rl',
          'text-orientation': 'sideways',
        },
      });
    },
    require('flowbite/plugin')
  ],
}