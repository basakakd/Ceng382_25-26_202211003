const fs = require("fs");

const filePath = "./wwwroot/data/turkey-districts.json"; // dosyanın yolu farklıysa düzelt
const cities = JSON.parse(fs.readFileSync(filePath, "utf8"));

async function getCoordinates(city, district) {
  const query = encodeURIComponent(`${district}, ${city}, Türkiye`);
  const url = `https://nominatim.openstreetmap.org/search?q=${query}&format=json&limit=1`;

  const response = await fetch(url, {
    headers: {
      "User-Agent": "PixelEatsProject/1.0",
    },
  });

  const data = await response.json();

  if (data.length === 0) {
    return { latitude: 0, longitude: 0 };
  }

  return {
    latitude: parseFloat(data[0].lat),
    longitude: parseFloat(data[0].lon),
  };
}

async function run() {
  for (const city of cities) {
    for (const district of city.districts) {
      if (district.latitude && district.longitude) {
        continue;
      }

      console.log(`Getting: ${city.name} / ${district.name}`);

      const coords = await getCoordinates(city.name, district.name);

      district.latitude = coords.latitude;
      district.longitude = coords.longitude;

      await new Promise((resolve) => setTimeout(resolve, 1100));
    }
  }

  fs.writeFileSync(filePath, JSON.stringify(cities, null, 2), "utf8");

  console.log("Coordinates added successfully.");
}

run();
