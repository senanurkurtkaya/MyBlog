import type { NextConfig } from "next";

const apiBaseUrl = process.env.API_BASE_URL;

if (!apiBaseUrl) {
  throw new Error("API_BASE_URL tanımlı değil. .env.local dosyasını kontrol et.");
}

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: "/media/:path*",
        destination: `${apiBaseUrl}/media/:path*`,
      },
    ];
  },

  images: {
    localPatterns: [
      {
        pathname: "/empty-cat.png",
        search: "",
      },
    ],
  },
};

export default nextConfig;