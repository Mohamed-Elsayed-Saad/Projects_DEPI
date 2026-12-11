/* Tailwind CDN theme — Aid Amena design tokens (DESIGN.md) */
tailwind.config = {
  corePlugins: { preflight: false },
  theme: {
    extend: {
      colors: {
        ink: "#0A0A0A",
        "ink-soft": "#181D1B",
        canvas: "#F7FBF8",
        line: "#ECEFEC",
        soft: "#F1F2F2",
        muted: "#8A8F8C",
        mint: { DEFAULT: "#1FE57A", deep: "#0D7A3E", soft: "#E8FCF1", bright: "#49FE8F" },
        amber: { DEFAULT: "#F5B83D", deep: "#8F640C", soft: "#FDF3E0" },
        coral: { DEFAULT: "#F25C5C", deep: "#A82626", soft: "#FDECEC" }
      },
      fontFamily: {
        sans: ['"Plus Jakarta Sans"', "system-ui", "sans-serif"],
        arabic: ['"IBM Plex Sans Arabic"', "system-ui", "sans-serif"]
      },
      borderRadius: { xl: "1.5rem", "2xl": "2rem", "3xl": "3rem" },
      boxShadow: {
        card: "0 10px 30px -4px rgba(10,10,10,.03), 0 4px 12px -2px rgba(10,10,10,.015)",
        float: "0 20px 40px -8px rgba(10,10,10,.08), 0 8px 16px -4px rgba(10,10,10,.03)"
      }
    }
  }
};
