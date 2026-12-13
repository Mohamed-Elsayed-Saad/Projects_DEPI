# Egypt location reference data

The governorate, district, and shiyakha names in the JSON files come from the
[Egypt Administrative Divisions dataset](https://github.com/open-admin-data/egypt-administrative-divisions),
published by Open Admin Data under the Creative Commons Attribution 4.0
International (CC BY 4.0) license. The source describes 27 governorates, 365
districts, and 5,716 shiyakhas and was last updated on 2026-09-08.

The application stores level 1 as `Governorate`, level 2 as `City` (city,
markaz, or district), and level 3 as `Village` (village, neighborhood, or
shiyakha). These labels describe the app's location picker; Egypt's exact local
administrative terminology varies by area.
