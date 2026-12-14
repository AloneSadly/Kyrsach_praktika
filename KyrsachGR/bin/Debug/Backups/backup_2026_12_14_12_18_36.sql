SET FOREIGN_KEY_CHECKS=0;
DROP TABLE IF EXISTS `categories`;
CREATE TABLE `categories` (
  `categ_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  PRIMARY KEY (`categ_id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `categories` VALUES (1, 'Для гостиной');
INSERT INTO `categories` VALUES (2, 'Для спальни');
INSERT INTO `categories` VALUES (3, 'Для кухни');
INSERT INTO `categories` VALUES (4, 'Для детской');
INSERT INTO `categories` VALUES (5, 'Для ванной');
INSERT INTO `categories` VALUES (6, 'Для прихожей');
INSERT INTO `categories` VALUES (7, 'Для офиса');
INSERT INTO `categories` VALUES (8, 'Для кабинета');
INSERT INTO `categories` VALUES (9, 'Для дачи');
INSERT INTO `categories` VALUES (10, 'Для ресторана');
INSERT INTO `categories` VALUES (11, 'Классические');
INSERT INTO `categories` VALUES (12, 'Современные');
INSERT INTO `categories` VALUES (13, 'Минимализм');
INSERT INTO `categories` VALUES (14, 'Прованс');
INSERT INTO `categories` VALUES (15, 'Скандинавский стиль');
INSERT INTO `categories` VALUES (16, 'Лофт');
INSERT INTO `categories` VALUES (17, 'Хай-тек');
INSERT INTO `categories` VALUES (18, 'Модерн');
INSERT INTO `categories` VALUES (19, 'Арт-деко');
INSERT INTO `categories` VALUES (20, 'Барокко');
INSERT INTO `categories` VALUES (21, 'С 3D-эффектом');
INSERT INTO `categories` VALUES (22, 'Фотообои');
INSERT INTO `categories` VALUES (23, 'С цветочным принтом');
INSERT INTO `categories` VALUES (24, 'С геометрическим узором');
INSERT INTO `categories` VALUES (25, 'С полосками');
INSERT INTO `categories` VALUES (26, 'В клетку');
INSERT INTO `categories` VALUES (27, 'С орнаментом');
INSERT INTO `categories` VALUES (28, 'С растительным мотивом');
INSERT INTO `categories` VALUES (29, 'С животным принтом');
INSERT INTO `categories` VALUES (30, 'С морским мотивом');
INSERT INTO `categories` VALUES (31, 'Однотонные');
INSERT INTO `categories` VALUES (32, 'С текстурой');
INSERT INTO `categories` VALUES (33, 'Под покраску');
INSERT INTO `categories` VALUES (34, 'Моющиеся');
INSERT INTO `categories` VALUES (35, 'Влагостойкие');
INSERT INTO `categories` VALUES (36, 'Ударопрочные');
INSERT INTO `categories` VALUES (37, 'Теплоизоляционные');
INSERT INTO `categories` VALUES (38, 'Звукоизоляционные');
INSERT INTO `categories` VALUES (39, 'Экологичные');
INSERT INTO `categories` VALUES (40, 'Антибактериальные');
INSERT INTO `categories` VALUES (41, 'Премиум-класса');
INSERT INTO `categories` VALUES (42, 'Бюджетные');
INSERT INTO `categories` VALUES (43, 'Элитные');
INSERT INTO `categories` VALUES (44, 'Дизайнерские');
INSERT INTO `categories` VALUES (45, 'Ручной работы');
INSERT INTO `categories` VALUES (46, 'Импортные');
INSERT INTO `categories` VALUES (47, 'Отечественные');
INSERT INTO `categories` VALUES (48, 'Светящиеся');
INSERT INTO `categories` VALUES (49, 'С ароматом');
INSERT INTO `categories` VALUES (50, 'Интерактивные');

DROP TABLE IF EXISTS `color`;
CREATE TABLE `color` (
  `color_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  PRIMARY KEY (`color_id`)
) ENGINE=InnoDB AUTO_INCREMENT=53 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `color` VALUES (1, 'Бежевый');
INSERT INTO `color` VALUES (2, 'Серый');
INSERT INTO `color` VALUES (3, 'Розовый');
INSERT INTO `color` VALUES (4, 'Красный');
INSERT INTO `color` VALUES (5, 'Белый');
INSERT INTO `color` VALUES (6, 'Лаванда');
INSERT INTO `color` VALUES (7, 'Серебристый');
INSERT INTO `color` VALUES (8, 'Золотой');
INSERT INTO `color` VALUES (9, 'Черно-белый');
INSERT INTO `color` VALUES (10, 'Разноцветный');
INSERT INTO `color` VALUES (11, 'Голубой');
INSERT INTO `color` VALUES (12, 'Оливковый');
INSERT INTO `color` VALUES (13, 'Синий');
INSERT INTO `color` VALUES (14, 'Пудровый');
INSERT INTO `color` VALUES (15, 'Бордовый');
INSERT INTO `color` VALUES (16, 'Коричневый');
INSERT INTO `color` VALUES (17, 'Натуральный');
INSERT INTO `color` VALUES (18, 'Изумрудный');
INSERT INTO `color` VALUES (19, 'Черный');
INSERT INTO `color` VALUES (20, 'Кремовый');
INSERT INTO `color` VALUES (21, 'Терракотовый');
INSERT INTO `color` VALUES (22, 'Мятный');
INSERT INTO `color` VALUES (23, 'Персиковый');
INSERT INTO `color` VALUES (24, 'Лазурный');
INSERT INTO `color` VALUES (25, 'Графитовый');
INSERT INTO `color` VALUES (26, 'Мокко');
INSERT INTO `color` VALUES (27, 'Шалфейный');
INSERT INTO `color` VALUES (28, 'Вишневый');
INSERT INTO `color` VALUES (29, 'Лавандовый');
INSERT INTO `color` VALUES (30, 'Медный');
INSERT INTO `color` VALUES (31, 'Бронзовый');
INSERT INTO `color` VALUES (32, 'Платиновый');
INSERT INTO `color` VALUES (33, 'Угольный');
INSERT INTO `color` VALUES (34, 'Тиффани');
INSERT INTO `color` VALUES (35, 'Фуксия');
INSERT INTO `color` VALUES (36, 'Индиго');
INSERT INTO `color` VALUES (37, 'Хаки');
INSERT INTO `color` VALUES (38, 'Охра');
INSERT INTO `color` VALUES (39, 'Ультрамарин');
INSERT INTO `color` VALUES (40, 'Бирюзовый');
INSERT INTO `color` VALUES (41, 'Коралловый');
INSERT INTO `color` VALUES (42, 'Песочный');
INSERT INTO `color` VALUES (43, 'Каштановый');
INSERT INTO `color` VALUES (44, 'Кобальтовый');
INSERT INTO `color` VALUES (45, 'Малахитовый');
INSERT INTO `color` VALUES (46, 'Золотистый');
INSERT INTO `color` VALUES (47, 'Жемчужный');
INSERT INTO `color` VALUES (48, 'Бирюзовый');
INSERT INTO `color` VALUES (49, 'Сливовый');
INSERT INTO `color` VALUES (50, 'Малиновый');

DROP TABLE IF EXISTS `country`;
CREATE TABLE `country` (
  `country_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  PRIMARY KEY (`country_id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `country` VALUES (1, 'Россия');
INSERT INTO `country` VALUES (2, 'Германия');
INSERT INTO `country` VALUES (3, 'Италия');
INSERT INTO `country` VALUES (4, 'Бельгия');
INSERT INTO `country` VALUES (5, 'Швеция');
INSERT INTO `country` VALUES (6, 'Франция');
INSERT INTO `country` VALUES (7, 'США');
INSERT INTO `country` VALUES (8, 'Китай');
INSERT INTO `country` VALUES (9, 'Португалия');
INSERT INTO `country` VALUES (10, 'Индия');
INSERT INTO `country` VALUES (11, 'Великобритания');
INSERT INTO `country` VALUES (12, 'Испания');
INSERT INTO `country` VALUES (13, 'Польша');
INSERT INTO `country` VALUES (14, 'Турция');
INSERT INTO `country` VALUES (15, 'Южная Корея');
INSERT INTO `country` VALUES (16, 'Япония');
INSERT INTO `country` VALUES (17, 'Бразилия');
INSERT INTO `country` VALUES (18, 'Канада');
INSERT INTO `country` VALUES (19, 'Австралия');
INSERT INTO `country` VALUES (20, 'Нидерланды');
INSERT INTO `country` VALUES (21, 'Австрия');
INSERT INTO `country` VALUES (22, 'Швейцария');
INSERT INTO `country` VALUES (23, 'Греция');
INSERT INTO `country` VALUES (24, 'Египет');
INSERT INTO `country` VALUES (25, 'Марокко');
INSERT INTO `country` VALUES (26, 'Тунис');
INSERT INTO `country` VALUES (27, 'Мексика');
INSERT INTO `country` VALUES (28, 'Аргентина');
INSERT INTO `country` VALUES (29, 'Чили');
INSERT INTO `country` VALUES (30, 'Перу');
INSERT INTO `country` VALUES (31, 'Норвегия');
INSERT INTO `country` VALUES (32, 'Дания');
INSERT INTO `country` VALUES (33, 'Финляндия');
INSERT INTO `country` VALUES (34, 'Исландия');
INSERT INTO `country` VALUES (35, 'Чехия');
INSERT INTO `country` VALUES (36, 'Словакия');
INSERT INTO `country` VALUES (37, 'Венгрия');
INSERT INTO `country` VALUES (38, 'Румыния');
INSERT INTO `country` VALUES (39, 'Болгария');
INSERT INTO `country` VALUES (40, 'Сербия');
INSERT INTO `country` VALUES (41, 'Хорватия');
INSERT INTO `country` VALUES (42, 'Словения');
INSERT INTO `country` VALUES (43, 'Украина');
INSERT INTO `country` VALUES (44, 'Беларусь');
INSERT INTO `country` VALUES (45, 'Казахстан');
INSERT INTO `country` VALUES (46, 'Узбекистан');
INSERT INTO `country` VALUES (47, 'Таиланд');
INSERT INTO `country` VALUES (48, 'Вьетнам');
INSERT INTO `country` VALUES (49, 'Индонезия');
INSERT INTO `country` VALUES (50, 'Филиппины');

DROP TABLE IF EXISTS `material`;
CREATE TABLE `material` (
  `material_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `descript` text,
  PRIMARY KEY (`material_id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `material` VALUES (1, 'Бумага', 'Классический бюджетный вариант');
INSERT INTO `material` VALUES (2, 'Винил', 'Прочные и влагостойкие');
INSERT INTO `material` VALUES (3, 'Флизелин', 'Дышащие и прочные');
INSERT INTO `material` VALUES (4, 'Текстиль', 'Премиум-класс');
INSERT INTO `material` VALUES (5, 'Стеклохолст', 'Для покраски');
INSERT INTO `material` VALUES (6, 'Акрил', 'Устойчивы к выгоранию');
INSERT INTO `material` VALUES (7, 'Бамбук', 'Экзотика');
INSERT INTO `material` VALUES (8, 'Джут', 'Натуральные');
INSERT INTO `material` VALUES (9, 'Пробка', 'Экологичные');
INSERT INTO `material` VALUES (10, 'Кожа', 'Элитные');
INSERT INTO `material` VALUES (11, 'Велюр', 'Мягкие на ощупь');
INSERT INTO `material` VALUES (12, 'Шелкография', 'Блестящие');
INSERT INTO `material` VALUES (13, 'Пенофол', 'Теплоизоляционные');
INSERT INTO `material` VALUES (14, 'Металлизированные', 'С металлическим блеском');
INSERT INTO `material` VALUES (15, 'Печать', 'С фотопечатью');
INSERT INTO `material` VALUES (16, 'Фотообои', 'С изображениями');
INSERT INTO `material` VALUES (17, 'Жидкие', 'Декоративное покрытие');
INSERT INTO `material` VALUES (18, 'Марсельские', 'Рельефные');
INSERT INTO `material` VALUES (19, 'Вспененные', 'Объемные');
INSERT INTO `material` VALUES (20, 'Гладкие', 'Для покраски');
INSERT INTO `material` VALUES (21, 'Рельефные', 'С фактурой');
INSERT INTO `material` VALUES (22, 'Тисненые', 'С рисунком');
INSERT INTO `material` VALUES (23, 'Структурные', 'Под покраску');
INSERT INTO `material` VALUES (24, 'Дублированные', 'Двухслойные');
INSERT INTO `material` VALUES (25, 'Самоклеящиеся', 'Для быстрого ремонта');
INSERT INTO `material` VALUES (26, 'Моющиеся', 'Легко очищаются');
INSERT INTO `material` VALUES (27, 'Влагостойкие', 'Для ванной');
INSERT INTO `material` VALUES (28, 'Термостойкие', 'Для кухни');
INSERT INTO `material` VALUES (29, 'Звукоизоляционные', 'С звукоизоляцией');
INSERT INTO `material` VALUES (30, 'Антибактериальные', 'С антибактериальным покрытием');
INSERT INTO `material` VALUES (31, 'Магнитные', 'С магнитной основой');
INSERT INTO `material` VALUES (32, 'Грифельные', 'Под меловую доску');
INSERT INTO `material` VALUES (33, 'Светящиеся', 'Со светящимся эффектом');
INSERT INTO `material` VALUES (34, 'Ароматизированные', 'С ароматом');
INSERT INTO `material` VALUES (35, 'Водоотталкивающие', 'С водоотталкивающим слоем');
INSERT INTO `material` VALUES (36, 'Огнеупорные', 'Огнестойкие');
INSERT INTO `material` VALUES (37, 'Антивандальные', 'Для общественных мест');
INSERT INTO `material` VALUES (38, 'Электростатические', 'Антистатические');
INSERT INTO `material` VALUES (39, 'Флуоресцентные', 'Со свечением в темноте');
INSERT INTO `material` VALUES (40, 'Голографические', 'С 3D-эффектом');
INSERT INTO `material` VALUES (41, 'Кристаллические', 'С кристаллическим блеском');
INSERT INTO `material` VALUES (42, 'Песочные', 'С эффектом песка');
INSERT INTO `material` VALUES (43, 'Каменные', 'Под камень');
INSERT INTO `material` VALUES (44, 'Кирпичные', 'Под кирпич');
INSERT INTO `material` VALUES (45, 'Деревянные', 'Под дерево');
INSERT INTO `material` VALUES (46, 'Мраморные', 'Под мрамор');
INSERT INTO `material` VALUES (47, 'Бетонные', 'Под бетон');
INSERT INTO `material` VALUES (48, 'Металлические', 'Под металл');
INSERT INTO `material` VALUES (49, 'Керамические', 'Под керамику');
INSERT INTO `material` VALUES (50, 'Мозаичные', 'С мозаичным узором');

DROP TABLE IF EXISTS `pattern`;
CREATE TABLE `pattern` (
  `pattern_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  PRIMARY KEY (`pattern_id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `pattern` VALUES (1, 'Орнамент');
INSERT INTO `pattern` VALUES (2, 'Геометрия');
INSERT INTO `pattern` VALUES (3, 'Цветочный');
INSERT INTO `pattern` VALUES (4, 'Кирпич');
INSERT INTO `pattern` VALUES (5, 'Однотонные');
INSERT INTO `pattern` VALUES (6, '3D');
INSERT INTO `pattern` VALUES (7, 'Фото');
INSERT INTO `pattern` VALUES (8, 'Детский');
INSERT INTO `pattern` VALUES (9, 'Морской');
INSERT INTO `pattern` VALUES (10, 'Текстура');
INSERT INTO `pattern` VALUES (11, 'Дамаск');
INSERT INTO `pattern` VALUES (12, 'Полоски');
INSERT INTO `pattern` VALUES (13, 'Клетка');
INSERT INTO `pattern` VALUES (14, 'Дерево');
INSERT INTO `pattern` VALUES (15, 'Камень');
INSERT INTO `pattern` VALUES (16, 'Мрамор');
INSERT INTO `pattern` VALUES (17, 'Бетон');
INSERT INTO `pattern` VALUES (18, 'Звезды');
INSERT INTO `pattern` VALUES (19, 'Рельеф');
INSERT INTO `pattern` VALUES (20, 'Тиснение');
INSERT INTO `pattern` VALUES (21, 'Структура');
INSERT INTO `pattern` VALUES (22, 'Абстракция');
INSERT INTO `pattern` VALUES (23, 'Гжель');
INSERT INTO `pattern` VALUES (24, 'Хохлома');
INSERT INTO `pattern` VALUES (25, 'Пейзаж');
INSERT INTO `pattern` VALUES (26, 'Дамский');
INSERT INTO `pattern` VALUES (27, 'Мультяшный');
INSERT INTO `pattern` VALUES (28, 'Космос');
INSERT INTO `pattern` VALUES (29, 'Геометрия 3D');
INSERT INTO `pattern` VALUES (30, 'Мозаика');
INSERT INTO `pattern` VALUES (31, 'Кружево');
INSERT INTO `pattern` VALUES (32, 'Виноград');
INSERT INTO `pattern` VALUES (33, 'Бамбук');
INSERT INTO `pattern` VALUES (34, 'Тропики');
INSERT INTO `pattern` VALUES (35, 'Сакура');
INSERT INTO `pattern` VALUES (36, 'Прованс');
INSERT INTO `pattern` VALUES (37, 'Шотландка');
INSERT INTO `pattern` VALUES (38, 'Гусиная лапка');
INSERT INTO `pattern` VALUES (39, 'Аргайл');
INSERT INTO `pattern` VALUES (40, 'Зигзаг');
INSERT INTO `pattern` VALUES (41, 'Волны');
INSERT INTO `pattern` VALUES (42, 'Горошек');
INSERT INTO `pattern` VALUES (43, 'Ромбы');
INSERT INTO `pattern` VALUES (44, 'Соты');
INSERT INTO `pattern` VALUES (45, 'Треугольники');
INSERT INTO `pattern` VALUES (46, 'Круги');
INSERT INTO `pattern` VALUES (47, 'Спирали');
INSERT INTO `pattern` VALUES (48, 'Плетение');
INSERT INTO `pattern` VALUES (49, 'Камуфляж');
INSERT INTO `pattern` VALUES (50, 'Абстракция 2');

DROP TABLE IF EXISTS `products`;
CREATE TABLE `products` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(200) NOT NULL,
  `description` text,
  `article` varchar(50) NOT NULL,
  `manufacturer` varchar(100) NOT NULL,
  `width` decimal(5,2) NOT NULL,
  `length` decimal(5,2) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `stock_quantity` int NOT NULL DEFAULT '0',
  `category_id` int NOT NULL,
  `material_material_id` int NOT NULL,
  `image_path` mediumblob,
  `country_country_id` int NOT NULL,
  `color_color_id` int NOT NULL,
  `pattern_pattern_id` int NOT NULL,
  PRIMARY KEY (`id`),
  KEY `category_id` (`category_id`),
  KEY `fk_products_color1` (`color_color_id`),
  KEY `fk_products_country1` (`country_country_id`),
  KEY `fk_products_material1` (`material_material_id`),
  KEY `fk_products_pattern1` (`pattern_pattern_id`),
  CONSTRAINT `fk_products_color1` FOREIGN KEY (`color_color_id`) REFERENCES `color` (`color_id`),
  CONSTRAINT `fk_products_country1` FOREIGN KEY (`country_country_id`) REFERENCES `country` (`country_id`),
  CONSTRAINT `fk_products_material1` FOREIGN KEY (`material_material_id`) REFERENCES `material` (`material_id`),
  CONSTRAINT `fk_products_pattern1` FOREIGN KEY (`pattern_pattern_id`) REFERENCES `pattern` (`pattern_id`),
  CONSTRAINT `products_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `categories` (`categ_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `products` VALUES (1, 'Обои Версаль', 'Классические обои', 'ART001', 'Rasch', 0.53, 10.05, 1500.00, 79, 11, 1, NULL, 2, 1, 1);
INSERT INTO `products` VALUES (2, 'Обои Модерн', 'Современные обои', 'ART002', 'Marburg', 0.53, 10.05, 2500.00, 26, 12, 2, NULL, 2, 2, 2);
INSERT INTO `products` VALUES (3, 'Обои Флора', 'Цветочный принт', 'ART003', 'Zambaiti', 0.70, 10.05, 3500.00, 50, 23, 3, NULL, 3, 3, 3);
INSERT INTO `products` VALUES (4, 'Обои Лофт', 'Под кирпич', 'ART004', 'Erismann', 0.53, 10.05, 2200.00, 54, 16, 5, NULL, 2, 4, 4);
INSERT INTO `products` VALUES (5, 'Обои Скандинавия', 'Минимализм', 'ART005', 'Sandberg', 0.53, 10.05, 2800.00, 50, 15, 3, NULL, 5, 5, 5);
INSERT INTO `products` VALUES (6, 'Обои Прованс', 'Мелкий цветочный узор', 'ART006', 'Casadeco', 0.53, 10.05, 3200.00, 45, 14, 1, NULL, 6, 6, 3);
INSERT INTO `products` VALUES (7, 'Обои Хай-Тек', '3D-эффект', 'ART007', 'Arte', 0.70, 10.05, 5500.00, 30, 17, 14, NULL, 4, 7, 6);
INSERT INTO `products` VALUES (8, 'Обои Барокко', 'Крупный узор', 'ART008', 'Sirpi', 0.70, 10.05, 6500.00, 25, 20, 12, NULL, 3, 8, 1);
INSERT INTO `products` VALUES (9, 'Обои Арт-Деко', 'Геометрический рисунок', 'ART009', 'Wallquest', 0.70, 10.05, 4800.00, 35, 19, 2, NULL, 7, 9, 2);
INSERT INTO `products` VALUES (10, 'Обои Фотообои', 'Панорама города', 'ART010', 'Komar', 2.50, 2.80, 8000.00, 15, 22, 16, NULL, 2, 10, 7);
INSERT INTO `products` VALUES (11, 'Обои Мишки', 'Для детской', 'ART011', 'Rasch', 0.53, 10.05, 2000.00, 60, 4, 1, NULL, 2, 11, 8);
INSERT INTO `products` VALUES (12, 'Обои Принцессы', 'Для девочек', 'ART012', 'AS Creation', 0.53, 10.05, 2000.00, 55, 4, 1, NULL, 2, 3, 8);
INSERT INTO `products` VALUES (13, 'Обои Для Кухни', 'Моющиеся', 'ART013', 'Erismann', 0.53, 10.05, 2500.00, 70, 3, 26, NULL, 2, 12, 5);
INSERT INTO `products` VALUES (14, 'Обои Для Ванной', 'Влагостойкие', 'ART014', 'Marburg', 0.53, 10.05, 3000.00, 40, 5, 27, NULL, 2, 13, 9);
INSERT INTO `products` VALUES (15, 'Обои Для Спальни', 'Мягкая текстура', 'ART015', 'Zambaiti', 0.70, 10.05, 4000.00, 45, 2, 4, NULL, 3, 14, 10);
INSERT INTO `products` VALUES (16, 'Обои Для Гостиной', 'Дамасский узор', 'ART016', 'Sirpi', 0.70, 10.05, 5000.00, 30, 1, 12, NULL, 3, 15, 11);
INSERT INTO `products` VALUES (17, 'Обои Белые', 'Классические белые', 'ART017', 'Erismann', 0.53, 10.05, 1200.00, 120, 31, 1, NULL, 2, 5, 5);
INSERT INTO `products` VALUES (18, 'Обои Серые', 'Под покраску', 'ART018', 'Erismann', 0.53, 10.05, 1200.00, 100, 33, 5, NULL, 2, 2, 5);
INSERT INTO `products` VALUES (19, 'Обои В Полоску', 'Вертикальные полоски', 'ART019', 'AS Creation', 0.53, 10.05, 1800.00, 65, 25, 1, NULL, 2, 13, 12);
INSERT INTO `products` VALUES (20, 'Обои В Клетку', 'Классическая клетка', 'ART020', 'Casadeco', 0.53, 10.05, 2200.00, 50, 26, 1, NULL, 6, 4, 13);
INSERT INTO `products` VALUES (21, 'Обои Под Дерево', 'Текстура дерева', 'ART021', 'Arte', 0.70, 10.05, 4500.00, 35, 44, 2, NULL, 4, 16, 14);
INSERT INTO `products` VALUES (22, 'Обои Под Камень', 'Текстура камня', 'ART022', 'Arte', 0.70, 10.05, 4500.00, 30, 43, 2, NULL, 4, 2, 15);
INSERT INTO `products` VALUES (23, 'Обои Под Мрамор', 'Мраморный узор', 'ART023', 'Wallquest', 0.70, 10.05, 5500.00, 25, 46, 14, NULL, 7, 5, 16);
INSERT INTO `products` VALUES (24, 'Обои Под Бетон', 'Текстура бетона', 'ART024', 'Arte', 0.70, 10.05, 5000.00, 28, 47, 2, NULL, 4, 2, 17);
INSERT INTO `products` VALUES (25, 'Обои Светящиеся', 'В темноте', 'ART025', 'Komar', 0.53, 10.05, 3500.00, 20, 48, 33, NULL, 2, 13, 18);
INSERT INTO `products` VALUES (26, 'Обои С Ароматом', 'Лаванда', 'ART026', 'AS Creation', 0.53, 10.05, 3000.00, 25, 49, 34, NULL, 2, 6, 3);
INSERT INTO `products` VALUES (27, 'Обои Интерактивные', 'Меловая доска', 'ART027', 'Komar', 0.53, 10.05, 4000.00, 18, 50, 32, NULL, 2, 19, 5);
INSERT INTO `products` VALUES (28, 'Обои Магнитные', 'Магнитная основа', 'ART028', 'Komar', 0.53, 10.05, 4500.00, 15, 50, 31, NULL, 2, 2, 5);
INSERT INTO `products` VALUES (29, 'Обои Жидкие', 'Для декора', 'ART029', 'Silk Plaster', 0.00, 0.00, 2500.00, 40, 17, 17, NULL, 1, 5, 10);
INSERT INTO `products` VALUES (30, 'Обои Стеклохолст', 'Под покраску', 'ART030', 'Oscar', 1.00, 50.00, 3000.00, 35, 33, 5, NULL, 1, 5, 5);
INSERT INTO `products` VALUES (31, 'уцуцк', 'こんにちは', 'こんにちは', 'こんにちは', 0.50, 2.50, 300.00, 0, 42, 1, NULL, 2, 5, 5);
INSERT INTO `products` VALUES (32, 'Обои Виниловые', 'Прочные', 'ART032', 'Marburg', 0.53, 10.05, 1800.00, 90, 42, 2, NULL, 2, 1, 5);
INSERT INTO `products` VALUES (33, 'Обои Флизелиновые', 'Дышащие', 'ART033', 'Erismann', 0.53, 10.05, 1500.00, 110, 33, 3, NULL, 2, 5, 5);
INSERT INTO `products` VALUES (34, 'Обои Текстильные', 'Премиум', 'ART034', 'Zambaiti', 0.70, 10.05, 8500.00, 12, 41, 4, NULL, 3, 1, 10);
INSERT INTO `products` VALUES (35, 'Обои Пробковые', 'Экологичные', 'ART035', 'Portugal Cork', 0.53, 10.05, 5500.00, 20, 39, 9, NULL, 9, 16, 10);
INSERT INTO `products` VALUES (36, 'Обои Бамбуковые', 'Экзотика', 'ART036', 'Bamboo', 0.53, 10.05, 4000.00, 22, 39, 7, NULL, 8, 17, 10);
INSERT INTO `products` VALUES (37, 'Обои Джутовые', 'Натуральные', 'ART037', 'Jute', 0.53, 10.05, 3800.00, 25, 39, 8, NULL, 10, 1, 10);
INSERT INTO `products` VALUES (38, 'Обои Кожаные', 'Элитные', 'ART038', 'Arte', 0.70, 10.05, 12000.00, 8, 43, 10, NULL, 4, 16, 10);
INSERT INTO `products` VALUES (39, 'Обои Велюровые', 'Мягкие', 'ART039', 'Zambaiti', 0.70, 10.05, 6500.00, 15, 41, 11, NULL, 3, 18, 10);
INSERT INTO `products` VALUES (40, 'Обои Шелкография', 'Блестящие', 'ART040', 'Sirpi', 0.70, 10.05, 7000.00, 18, 41, 12, NULL, 3, 8, 1);
INSERT INTO `products` VALUES (41, 'Обои Металлизированные', 'Металлический блеск', 'ART041', 'Arte', 0.70, 10.05, 6000.00, 20, 14, 14, NULL, 4, 7, 5);
INSERT INTO `products` VALUES (42, 'Обои Марсельские', 'Рельефные', 'ART042', 'Casadeco', 0.53, 10.05, 2500.00, 40, 21, 18, NULL, 6, 5, 19);
INSERT INTO `products` VALUES (43, 'Обои Вспененные', 'Объемные', 'ART043', 'Rasch', 0.53, 10.05, 2200.00, 45, 32, 19, NULL, 2, 5, 19);
INSERT INTO `products` VALUES (44, 'Обои Тисненые', 'С рисунком', 'ART044', 'AS Creation', 0.53, 10.05, 2800.00, 35, 28, 22, NULL, 2, 1, 20);
INSERT INTO `products` VALUES (45, 'Обои Структурные', 'Под покраску', 'ART045', 'Erismann', 0.53, 10.05, 2000.00, 50, 23, 23, NULL, 2, 5, 21);
INSERT INTO `products` VALUES (46, 'Обои Дублированные', 'Двухслойные', 'ART046', 'Marburg', 0.53, 10.05, 2400.00, 38, 23, 24, NULL, 2, 2, 5);
INSERT INTO `products` VALUES (47, 'Обои Самоклеящиеся', 'Для ремонта', 'ART047', 'AS Creation', 0.45, 5.00, 1500.00, 60, 23, 25, NULL, 2, 5, 5);
INSERT INTO `products` VALUES (48, 'Обои Термостойкие', 'Для кухни', 'ART048', 'Erismann', 0.53, 10.05, 3200.00, 30, 28, 28, NULL, 2, 2, 5);
INSERT INTO `products` VALUES (49, 'Обои Звукоизоляционные', 'С звукоизоляцией', 'ART049', 'Arte', 0.70, 10.05, 7500.00, 15, 38, 29, NULL, 4, 2, 10);
INSERT INTO `products` VALUES (50, 'Обои Антибактериальные', 'Антибактериальные', 'ART050', 'Marburg', 0.53, 10.05, 4500.00, 10, 40, 30, NULL, 2, 5, 5);
INSERT INTO `products` VALUES (51, 'Обои бумага', '', 'ART060', '', 0.50, 2.50, 1000.11, 10, 1, 1, NULL, 1, 1, 1);

DROP TABLE IF EXISTS `receipt_items`;
CREATE TABLE `receipt_items` (
  `receipt_items_id` int NOT NULL AUTO_INCREMENT,
  `receipt_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `price_per_unit` decimal(10,2) NOT NULL,
  PRIMARY KEY (`receipt_items_id`),
  KEY `receipt_id` (`receipt_id`),
  KEY `product_id` (`product_id`),
  CONSTRAINT `receipt_items_ibfk_1` FOREIGN KEY (`receipt_id`) REFERENCES `receipts` (`receipts_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  CONSTRAINT `receipt_items_ibfk_2` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=54 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `receipt_items` VALUES (1, 1, 1, 3, 1500.00);
INSERT INTO `receipt_items` VALUES (2, 2, 2, 2, 2500.00);
INSERT INTO `receipt_items` VALUES (3, 3, 3, 4, 3500.00);
INSERT INTO `receipt_items` VALUES (4, 4, 4, 1, 2200.00);
INSERT INTO `receipt_items` VALUES (5, 5, 5, 4, 2800.00);
INSERT INTO `receipt_items` VALUES (6, 6, 6, 2, 3200.00);
INSERT INTO `receipt_items` VALUES (7, 7, 7, 1, 5500.00);
INSERT INTO `receipt_items` VALUES (8, 8, 8, 1, 6500.00);
INSERT INTO `receipt_items` VALUES (9, 9, 9, 1, 4800.00);
INSERT INTO `receipt_items` VALUES (10, 10, 10, 1, 8000.00);
INSERT INTO `receipt_items` VALUES (11, 11, 11, 2, 2000.00);
INSERT INTO `receipt_items` VALUES (12, 12, 12, 2, 2000.00);
INSERT INTO `receipt_items` VALUES (13, 13, 13, 2, 2500.00);
INSERT INTO `receipt_items` VALUES (14, 14, 14, 2, 3000.00);
INSERT INTO `receipt_items` VALUES (15, 15, 15, 1, 4000.00);
INSERT INTO `receipt_items` VALUES (16, 16, 16, 1, 5000.00);
INSERT INTO `receipt_items` VALUES (17, 17, 17, 5, 1200.00);
INSERT INTO `receipt_items` VALUES (18, 18, 18, 4, 1200.00);
INSERT INTO `receipt_items` VALUES (19, 19, 19, 2, 1800.00);
INSERT INTO `receipt_items` VALUES (20, 20, 20, 2, 2200.00);
INSERT INTO `receipt_items` VALUES (21, 21, 21, 1, 4500.00);
INSERT INTO `receipt_items` VALUES (22, 22, 22, 1, 4500.00);
INSERT INTO `receipt_items` VALUES (23, 23, 23, 1, 5500.00);
INSERT INTO `receipt_items` VALUES (24, 24, 24, 1, 5000.00);
INSERT INTO `receipt_items` VALUES (25, 25, 25, 1, 3500.00);
INSERT INTO `receipt_items` VALUES (26, 26, 26, 1, 3000.00);
INSERT INTO `receipt_items` VALUES (27, 27, 27, 1, 4000.00);
INSERT INTO `receipt_items` VALUES (28, 28, 28, 1, 4500.00);
INSERT INTO `receipt_items` VALUES (29, 29, 29, 1, 2500.00);
INSERT INTO `receipt_items` VALUES (30, 30, 30, 1, 3000.00);
INSERT INTO `receipt_items` VALUES (31, 31, 31, 3, 800.00);
INSERT INTO `receipt_items` VALUES (32, 32, 32, 2, 1800.00);
INSERT INTO `receipt_items` VALUES (33, 33, 33, 3, 1500.00);
INSERT INTO `receipt_items` VALUES (34, 34, 34, 1, 8500.00);
INSERT INTO `receipt_items` VALUES (35, 35, 35, 1, 5500.00);
INSERT INTO `receipt_items` VALUES (36, 36, 36, 1, 4000.00);
INSERT INTO `receipt_items` VALUES (37, 37, 37, 1, 3800.00);
INSERT INTO `receipt_items` VALUES (38, 38, 38, 1, 12000.00);
INSERT INTO `receipt_items` VALUES (39, 39, 39, 1, 6500.00);
INSERT INTO `receipt_items` VALUES (40, 40, 40, 1, 7000.00);
INSERT INTO `receipt_items` VALUES (41, 41, 41, 1, 6000.00);
INSERT INTO `receipt_items` VALUES (42, 42, 42, 2, 2500.00);
INSERT INTO `receipt_items` VALUES (43, 43, 43, 2, 2200.00);
INSERT INTO `receipt_items` VALUES (44, 44, 44, 1, 2800.00);
INSERT INTO `receipt_items` VALUES (45, 45, 45, 2, 2000.00);
INSERT INTO `receipt_items` VALUES (46, 46, 46, 2, 2400.00);
INSERT INTO `receipt_items` VALUES (47, 47, 47, 2, 1500.00);
INSERT INTO `receipt_items` VALUES (48, 48, 48, 2, 3200.00);
INSERT INTO `receipt_items` VALUES (49, 49, 49, 1, 7500.00);
INSERT INTO `receipt_items` VALUES (50, 50, 50, 2, 4500.00);
INSERT INTO `receipt_items` VALUES (51, 51, 2, 2, 2500.00);
INSERT INTO `receipt_items` VALUES (52, 51, 4, 6, 2200.00);
INSERT INTO `receipt_items` VALUES (53, 51, 1, 1, 1500.00);

DROP TABLE IF EXISTS `receipts`;
CREATE TABLE `receipts` (
  `receipts_id` int NOT NULL AUTO_INCREMENT,
  `sale_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `total_amount` decimal(10,2) NOT NULL DEFAULT '0.00',
  `seller_id` int NOT NULL,
  `customer_name` varchar(100) NOT NULL,
  `customer_phone` varchar(20) NOT NULL,
  `status` varchar(50) NOT NULL DEFAULT 'в сборке',
  PRIMARY KEY (`receipts_id`),
  KEY `seller_id` (`seller_id`),
  CONSTRAINT `receipts_ibfk_1` FOREIGN KEY (`seller_id`) REFERENCES `users` (`user_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `receipts` VALUES (1, '2026-01-15 10:30:00', 4500.00, 4, 'Иванов Алексей Петрович', '+79001110001', 'в сборке');
INSERT INTO `receipts` VALUES (2, '2026-01-15 11:45:00', 7200.00, 5, 'Смирнова Ольга Викторовна', '+79001110002', 'в сборке');
INSERT INTO `receipts` VALUES (3, '2026-01-16 09:15:00', 15000.00, 6, 'Кузнецов Дмитрий Сергеевич', '+79001110003', 'в сборке');
INSERT INTO `receipts` VALUES (4, '2026-01-16 14:20:00', 3200.00, 7, 'Попова Анна Андреевна', '+79001110004', 'в сборке');
INSERT INTO `receipts` VALUES (5, '2026-01-17 16:00:00', 12500.00, 8, 'Васильев Михаил Игоревич', '+79001110005', 'в сборке');
INSERT INTO `receipts` VALUES (6, '2026-01-17 17:30:00', 6800.00, 9, 'Новикова Елена Александровна', '+79001110006', 'в сборке');
INSERT INTO `receipts` VALUES (7, '2026-01-18 10:00:00', 9500.00, 10, 'Морозов Андрей Николаевич', '+79001110007', 'в сборке');
INSERT INTO `receipts` VALUES (8, '2026-01-18 12:15:00', 11000.00, 11, 'Волкова Ирина Дмитриевна', '+79001110008', 'в сборке');
INSERT INTO `receipts` VALUES (9, '2026-01-19 15:45:00', 2800.00, 12, 'Соколов Никита Владимирович', '+79001110009', 'в сборке');
INSERT INTO `receipts` VALUES (10, '2026-01-19 18:00:00', 35000.00, 13, 'Лебедева Татьяна Алексеевна', '+79001110010', 'в сборке');
INSERT INTO `receipts` VALUES (11, '2026-01-20 09:30:00', 5400.00, 14, 'Козлов Артем Игоревич', '+79001110011', 'в сборке');
INSERT INTO `receipts` VALUES (12, '2026-01-20 11:00:00', 8200.00, 15, 'Степанова Мария Валерьевна', '+79001110012', 'в сборке');
INSERT INTO `receipts` VALUES (13, '2026-01-21 13:20:00', 6800.00, 16, 'Николаев Павел Дмитриевич', '+79001110013', 'в сборке');
INSERT INTO `receipts` VALUES (14, '2026-01-21 16:40:00', 22000.00, 17, 'Орлова Наталья Ивановна', '+79001110014', 'в сборке');
INSERT INTO `receipts` VALUES (15, '2026-01-22 10:10:00', 3500.00, 18, 'Федоров Сергей Александрович', '+79001110015', 'в сборке');
INSERT INTO `receipts` VALUES (16, '2026-01-22 14:30:00', 7500.00, 19, 'Андреева Юлия Петровна', '+79001110016', 'в сборке');
INSERT INTO `receipts` VALUES (17, '2026-01-23 12:00:00', 18000.00, 20, 'Макаров Владимир Сергеевич', '+79001110017', 'в сборке');
INSERT INTO `receipts` VALUES (18, '2026-01-23 15:15:00', 4200.00, 21, 'Захарова Ксения Андреевна', '+79001110018', 'в сборке');
INSERT INTO `receipts` VALUES (19, '2026-01-24 09:45:00', 6500.00, 22, 'Белов Максим Олегович', '+79001110019', 'в сборке');
INSERT INTO `receipts` VALUES (20, '2026-01-24 11:30:00', 9000.00, 23, 'Комарова Дарья Игоревна', '+79001110020', 'в сборке');
INSERT INTO `receipts` VALUES (21, '2026-01-25 14:00:00', 3800.00, 24, 'Гусев Егор Николаевич', '+79001110021', 'в сборке');
INSERT INTO `receipts` VALUES (22, '2026-01-25 16:20:00', 12000.00, 25, 'Киселева Алина Дмитриевна', '+79001110022', 'в сборке');
INSERT INTO `receipts` VALUES (23, '2026-01-26 10:50:00', 7500.00, 26, 'Титов Роман Владимирович', '+79001110023', 'в сборке');
INSERT INTO `receipts` VALUES (24, '2026-01-26 13:10:00', 4800.00, 27, 'Миронова Полина Сергеевна', '+79001110024', 'в сборке');
INSERT INTO `receipts` VALUES (25, '2026-01-27 15:30:00', 5500.00, 28, 'Крылов Денис Андреевич', '+79001110025', 'в сборке');
INSERT INTO `receipts` VALUES (26, '2026-01-27 17:00:00', 4500.00, 29, 'Фомина Вероника Игоревна', '+79001110026', 'в сборке');
INSERT INTO `receipts` VALUES (27, '2026-01-28 09:00:00', 14000.00, 30, 'Громов Кирилл Павлович', '+79001110027', 'в сборке');
INSERT INTO `receipts` VALUES (28, '2026-01-28 12:40:00', 6000.00, 31, 'Соболева Ева Дмитриевна', '+79001110028', 'в сборке');
INSERT INTO `receipts` VALUES (29, '2026-01-29 14:50:00', 4200.00, 32, 'Панов Матвей Сергеевич', '+79001110029', 'в сборке');
INSERT INTO `receipts` VALUES (30, '2026-01-29 16:10:00', 6800.00, 33, 'Тарасова София Алексеевна', '+79001110030', 'в сборке');
INSERT INTO `receipts` VALUES (31, '2026-01-30 10:20:00', 7200.00, 34, 'Жуков Лев Николаевич', '+79001110031', 'в сборке');
INSERT INTO `receipts` VALUES (32, '2026-01-30 13:00:00', 5800.00, 35, 'Егорова Милана Игоревна', '+79001110032', 'в сборке');
INSERT INTO `receipts` VALUES (33, '2026-01-31 15:20:00', 9500.00, 36, 'Богданов Марк Дмитриевич', '+79001110033', 'в сборке');
INSERT INTO `receipts` VALUES (34, '2026-01-31 17:40:00', 11000.00, 37, 'Виноградова Алиса Сергеевна', '+79001110034', 'в сборке');
INSERT INTO `receipts` VALUES (35, '2026-02-01 09:50:00', 3500.00, 38, 'Воробьев Тимофей Андреевич', '+79001110035', 'в сборке');
INSERT INTO `receipts` VALUES (36, '2026-02-01 12:30:00', 8500.00, 39, 'Куликова Кира Павловна', '+79001110036', 'в сборке');
INSERT INTO `receipts` VALUES (37, '2026-02-02 14:10:00', 4800.00, 40, 'Романов Арсений Олегович', '+79001110037', 'в сборке');
INSERT INTO `receipts` VALUES (38, '2026-02-02 16:50:00', 12500.00, 41, 'Горбунова Варвара Игоревна', '+79001110038', 'в сборке');
INSERT INTO `receipts` VALUES (39, '2026-02-03 10:40:00', 6500.00, 42, 'Александров Даниил Сергеевич', '+79001110039', 'в сборке');
INSERT INTO `receipts` VALUES (40, '2026-02-03 13:20:00', 9200.00, 43, 'Медведева Арина Дмитриевна', '+79001110040', 'в сборке');
INSERT INTO `receipts` VALUES (41, '2026-02-04 15:00:00', 5800.00, 44, 'Ершов Илья Андреевич', '+79001110041', 'в сборке');
INSERT INTO `receipts` VALUES (42, '2026-02-04 17:30:00', 15000.00, 45, 'Полякова Есения Павловна', '+79001110042', 'в сборке');
INSERT INTO `receipts` VALUES (43, '2026-02-05 09:20:00', 3200.00, 46, 'Никитин Савелий Олегович', '+79001110043', 'в сборке');
INSERT INTO `receipts` VALUES (44, '2026-02-05 11:50:00', 7800.00, 47, 'Лазарева Амелия Игоревна', '+79001110044', 'в сборке');
INSERT INTO `receipts` VALUES (45, '2026-02-06 14:30:00', 13500.00, 48, 'Филиппов Мирон Сергеевич', '+79001110045', 'в сборке');
INSERT INTO `receipts` VALUES (46, '2026-02-06 16:00:00', 5400.00, 49, 'Щербакова Василиса Дмитриевна', '+79001110046', 'в сборке');
INSERT INTO `receipts` VALUES (47, '2026-02-07 10:15:00', 8800.00, 50, 'Захаров Артемий Андреевич', '+79001110047', 'в сборке');
INSERT INTO `receipts` VALUES (48, '2026-02-07 12:45:00', 4200.00, 3, 'Семенова Злата Павловна', '+79001110048', 'в сборке');
INSERT INTO `receipts` VALUES (49, '2026-02-08 15:10:00', 16800.00, 4, 'Голубев Тимофей Максимович', '+79001110049', 'в сборке');
INSERT INTO `receipts` VALUES (50, '2026-02-08 17:20:00', 7500.00, 5, 'Кудрявцева Анастасия Павловна', '+79001110050', 'в сборке');
INSERT INTO `receipts` VALUES (51, '2026-12-10 13:09:35', 19700.00, 3, 'Кирилл', '+7(111)111-11-11', 'в сборке');

DROP TABLE IF EXISTS `role`;
CREATE TABLE `role` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  PRIMARY KEY (`role_id`)
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `role` VALUES (1, 'Администратор');
INSERT INTO `role` VALUES (2, 'Товаровед');
INSERT INTO `role` VALUES (3, 'Продавец');
INSERT INTO `role` VALUES (4, 'Менеджер');
INSERT INTO `role` VALUES (5, 'Кладовщик');
INSERT INTO `role` VALUES (6, 'Бухгалтер');
INSERT INTO `role` VALUES (7, 'Директор');
INSERT INTO `role` VALUES (8, 'Стажер');
INSERT INTO `role` VALUES (9, 'Гость');
INSERT INTO `role` VALUES (10, 'Тестировщик');
INSERT INTO `role` VALUES (11, 'Роль 11');
INSERT INTO `role` VALUES (12, 'Роль 12');
INSERT INTO `role` VALUES (13, 'Роль 13');
INSERT INTO `role` VALUES (14, 'Роль 14');
INSERT INTO `role` VALUES (15, 'Роль 15');
INSERT INTO `role` VALUES (16, 'Роль 16');
INSERT INTO `role` VALUES (17, 'Роль 17');
INSERT INTO `role` VALUES (18, 'Роль 18');
INSERT INTO `role` VALUES (19, 'Роль 19');
INSERT INTO `role` VALUES (20, 'Роль 20');
INSERT INTO `role` VALUES (21, 'Роль 21');
INSERT INTO `role` VALUES (22, 'Роль 22');
INSERT INTO `role` VALUES (23, 'Роль 23');
INSERT INTO `role` VALUES (24, 'Роль 24');
INSERT INTO `role` VALUES (25, 'Роль 25');
INSERT INTO `role` VALUES (26, 'Роль 26');
INSERT INTO `role` VALUES (27, 'Роль 27');
INSERT INTO `role` VALUES (28, 'Роль 28');
INSERT INTO `role` VALUES (29, 'Роль 29');
INSERT INTO `role` VALUES (30, 'Роль 30');
INSERT INTO `role` VALUES (31, 'Роль 31');
INSERT INTO `role` VALUES (32, 'Роль 32');
INSERT INTO `role` VALUES (33, 'Роль 33');
INSERT INTO `role` VALUES (34, 'Роль 34');
INSERT INTO `role` VALUES (35, 'Роль 35');
INSERT INTO `role` VALUES (36, 'Роль 36');
INSERT INTO `role` VALUES (37, 'Роль 37');
INSERT INTO `role` VALUES (38, 'Роль 38');
INSERT INTO `role` VALUES (39, 'Роль 39');
INSERT INTO `role` VALUES (40, 'Роль 40');
INSERT INTO `role` VALUES (41, 'Роль 41');
INSERT INTO `role` VALUES (42, 'Роль 42');
INSERT INTO `role` VALUES (43, 'Роль 43');
INSERT INTO `role` VALUES (44, 'Роль 44');
INSERT INTO `role` VALUES (45, 'Роль 45');
INSERT INTO `role` VALUES (46, 'Роль 46');
INSERT INTO `role` VALUES (47, 'Роль 47');
INSERT INTO `role` VALUES (48, 'Роль 48');
INSERT INTO `role` VALUES (49, 'Роль 49');
INSERT INTO `role` VALUES (50, 'Роль 50');

DROP TABLE IF EXISTS `users`;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(150) NOT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(20) NOT NULL,
  `login` varchar(25) NOT NULL,
  `pass` varchar(50) NOT NULL,
  `Role_role` int NOT NULL,
  PRIMARY KEY (`user_id`),
  KEY `fk_users_Role1_idx` (`Role_role`),
  CONSTRAINT `fk_users_role` FOREIGN KEY (`Role_role`) REFERENCES `role` (`role_id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `users` VALUES (1, 'Иванов Иван Иванович', 'ivanov@oboi.ru', '+7(900)111-22-33', 'admin1', 'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=', 1);
INSERT INTO `users` VALUES (2, 'Петров Петр Петрович', 'petrov@oboi.ru', '+7(900)111-22-44', 'manager', 'hmSFeWz6jXwM9xEWQCBbgwdkM1R1d1EdgfgDCumezqU=', 2);
INSERT INTO `users` VALUES (3, 'Сидоров Сидор Сидорович', 'sidorov@oboi.ru', '+7(900)111-22-55', 'user', 'gxwjeSjmISvtqkRRpRSs4xdFYvZ2H2oVei/lCCs24vs=', 3);
INSERT INTO `users` VALUES (4, 'Кузнецова Анна Сергеевна', 'kuznetsova@oboi.ru', '+7(900)111-22-66', 'seller1', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (5, 'Смирнов Алексей Владимирович', 'smirnov@oboi.ru', '+79001112277', 'seller2', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (6, 'Попова Мария Ивановна', 'popova@oboi.ru', '+79001112288', 'seller3', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (7, 'Васильев Дмитрий Олегович', 'vasiliev@oboi.ru', '+79001112299', 'seller4', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (8, 'Новикова Елена Петровна', 'novikova@oboi.ru', '+79001112300', 'seller5', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (9, 'Морозов Андрей Николаевич', 'morozov@oboi.ru', '+79001112311', 'seller6', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (10, 'Волкова Ольга Дмитриевна', 'volkova@oboi.ru', '+79001112322', 'seller7', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (11, 'Соколов Никита Андреевич', 'sokolov@oboi.ru', '+79001112333', 'seller8', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (12, 'Лебедева Татьяна Сергеевна', 'lebedeva@oboi.ru', '+79001112344', 'seller9', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (13, 'Козлов Артем Игоревич', 'kozlov@oboi.ru', '+79001112355', 'seller10', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (14, 'Степанова Ирина Валерьевна', 'stepanova@oboi.ru', '+79001112366', 'seller11', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (15, 'Николаев Павел Дмитриевич', 'nikolaev@oboi.ru', '+79001112377', 'seller12', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (16, 'Орлова Наталья Ивановна', 'orlova@oboi.ru', '+79001112388', 'seller13', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (17, 'Федоров Сергей Алексеевич', 'fedorov@oboi.ru', '+79001112399', 'seller14', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (18, 'Андреева Юлия Петровна', 'andreeva@oboi.ru', '+79001112400', 'seller15', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (19, 'Макаров Владимир Сергеевич', 'makarov@oboi.ru', '+79001112411', 'seller16', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (20, 'Захарова Ксения Андреевна', 'zaharova@oboi.ru', '+79001112422', 'seller17', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (21, 'Белов Максим Олегович', 'belov@oboi.ru', '+79001112433', 'seller18', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (22, 'Комарова Дарья Игоревна', 'komarova@oboi.ru', '+79001112444', 'seller19', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (23, 'Гусев Егор Николаевич', 'gusev@oboi.ru', '+79001112455', 'seller20', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (24, 'Киселева Алина Дмитриевна', 'kiseleva@oboi.ru', '+79001112466', 'seller21', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (25, 'Титов Роман Владимирович', 'titov@oboi.ru', '+79001112477', 'seller22', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (26, 'Миронова Полина Сергеевна', 'mironova@oboi.ru', '+79001112488', 'seller23', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (27, 'Крылов Денис Андреевич', 'krylov@oboi.ru', '+79001112499', 'seller24', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (28, 'Фомина Вероника Игоревна', 'fomina@oboi.ru', '+79001112500', 'seller25', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (29, 'Громов Кирилл Павлович', 'gromov@oboi.ru', '+79001112511', 'seller26', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (30, 'Соболева Ева Дмитриевна', 'soboleva@oboi.ru', '+79001112522', 'seller27', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (31, 'Панов Матвей Сергеевич', 'panov@oboi.ru', '+79001112533', 'seller28', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (32, 'Тарасова София Алексеевна', 'tarasova@oboi.ru', '+79001112544', 'seller29', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (33, 'Жуков Лев Николаевич', 'zhukov@oboi.ru', '+79001112555', 'seller30', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (34, 'Егорова Милана Игоревна', 'egorova@oboi.ru', '+79001112566', 'seller31', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (35, 'Богданов Марк Дмитриевич', 'bogdanov@oboi.ru', '+79001112577', 'seller32', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (36, 'Виноградова Алиса Сергеевна', 'vinogradova@oboi.ru', '+79001112588', 'seller33', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (37, 'Воробьев Тимофей Андреевич', 'vorobiev@oboi.ru', '+79001112599', 'seller34', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (38, 'Куликова Кира Павловна', 'kulikova@oboi.ru', '+79001112600', 'seller35', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (39, 'Романов Арсений Олегович', 'romanov@oboi.ru', '+79001112611', 'seller36', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (40, 'Горбунова Варвара Игоревна', 'gorbunova@oboi.ru', '+79001112622', 'seller37', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (41, 'Александров Даниил Сергеевич', 'alexandrov@oboi.ru', '+79001112633', 'seller38', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (42, 'Медведева Арина Дмитриевна', 'medvedeva@oboi.ru', '+79001112644', 'seller39', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (43, 'Ершов Илья Андреевич', 'ershov@oboi.ru', '+79001112655', 'seller40', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (44, 'Полякова Есения Павловна', 'polyakova@oboi.ru', '+79001112666', 'seller41', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (45, 'Никитин Савелий Олегович', 'nikitin@oboi.ru', '+79001112677', 'seller42', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (46, 'Лазарева Амелия Игоревна', 'lazareva@oboi.ru', '+79001112688', 'seller43', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (47, 'Филиппов Мирон Сергеевич', 'filippov@oboi.ru', '+79001112699', 'seller44', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (48, 'Щербакова Василиса Дмитриевна', 'shcherbakova@oboi.ru', '+79001112700', 'seller45', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (49, 'Захаров Артемий Андреевич', 'zaharov2@oboi.ru', '+79001112711', 'seller46', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);
INSERT INTO `users` VALUES (50, 'Семенова Злата Павловна', 'semenova@oboi.ru', '+79001112722', 'seller47', 'XohImNoUpT7vX9tU5Fq7V3d2B5jS4S5c6v7b8n9m0p1=', 3);

DROP TABLE IF EXISTS `write_offs`;
CREATE TABLE `write_offs` (
  `write_off_id` int NOT NULL AUTO_INCREMENT,
  `write_off_date` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `user_id` int NOT NULL,
  `product_id` int NOT NULL,
  `quantity` int NOT NULL,
  `total_amount` decimal(10,2) NOT NULL,
  `reason` varchar(255) NOT NULL,
  PRIMARY KEY (`write_off_id`),
  KEY `user_id` (`user_id`),
  KEY `product_id` (`product_id`),
  CONSTRAINT `fk_wo_product` FOREIGN KEY (`product_id`) REFERENCES `products` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT `fk_wo_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
INSERT INTO `write_offs` VALUES (1, '2026-12-14 12:17:44', 2, 2, 6, 15000.00, 'Порча');
INSERT INTO `write_offs` VALUES (2, '2026-12-14 12:17:44', 2, 2, 6, 15000.00, 'Порча');

SET FOREIGN_KEY_CHECKS=1;
