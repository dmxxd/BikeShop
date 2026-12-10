/* ------------------------------------------------------------------
   ВелосипедДрайв — скрипт базы данных SQL Server
   Создаётся из файлов импорта задания модуля 1.
   Запуск: sqlcmd -S .\SQLEXPRESS -E -C -i database.sql
   ------------------------------------------------------------------ */

IF DB_ID(N'bikeshop') IS NULL CREATE DATABASE bikeshop;
GO
USE bikeshop;
GO

/* Очистка при повторном запуске */
IF OBJECT_ID(N'dbo.order_items', N'U') IS NOT NULL DROP TABLE dbo.order_items;
IF OBJECT_ID(N'dbo.orders', N'U') IS NOT NULL DROP TABLE dbo.orders;
IF OBJECT_ID(N'dbo.products', N'U') IS NOT NULL DROP TABLE dbo.products;
IF OBJECT_ID(N'dbo.order_statuses', N'U') IS NOT NULL DROP TABLE dbo.order_statuses;
IF OBJECT_ID(N'dbo.pickup_points', N'U') IS NOT NULL DROP TABLE dbo.pickup_points;
IF OBJECT_ID(N'dbo.manufacturers', N'U') IS NOT NULL DROP TABLE dbo.manufacturers;
IF OBJECT_ID(N'dbo.suppliers', N'U') IS NOT NULL DROP TABLE dbo.suppliers;
IF OBJECT_ID(N'dbo.categories', N'U') IS NOT NULL DROP TABLE dbo.categories;
IF OBJECT_ID(N'dbo.users', N'U') IS NOT NULL DROP TABLE dbo.users;
IF OBJECT_ID(N'dbo.roles', N'U') IS NOT NULL DROP TABLE dbo.roles;
GO

CREATE TABLE dbo.roles (
  id   INT IDENTITY(1,1) PRIMARY KEY,
  name NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.users (
  id INT IDENTITY(1,1) PRIMARY KEY,
  role_id INT NOT NULL REFERENCES dbo.roles(id),
  full_name NVARCHAR(150) NOT NULL,
  login NVARCHAR(150) NOT NULL UNIQUE,
  password NVARCHAR(100) NOT NULL
);
CREATE TABLE dbo.categories (
  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE
);
CREATE TABLE dbo.suppliers (
  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE
);
CREATE TABLE dbo.manufacturers (
  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE
);
CREATE TABLE dbo.pickup_points (
  id INT IDENTITY(1,1) PRIMARY KEY, address NVARCHAR(300) NOT NULL UNIQUE
);
CREATE TABLE dbo.order_statuses (
  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(50) NOT NULL UNIQUE
);
CREATE TABLE dbo.products (
  id INT IDENTITY(1,1) PRIMARY KEY,
  article NVARCHAR(30) NOT NULL UNIQUE,
  name NVARCHAR(500) NOT NULL,
  unit NVARCHAR(20) NOT NULL DEFAULT N'шт.',
  price DECIMAL(18,2) NOT NULL CHECK (price >= 0),
  supplier_id INT REFERENCES dbo.suppliers(id),
  manufacturer_id INT REFERENCES dbo.manufacturers(id),
  category_id INT REFERENCES dbo.categories(id),
  discount INT NOT NULL DEFAULT 0 CHECK (discount BETWEEN 0 AND 100),
  stock INT NOT NULL DEFAULT 0 CHECK (stock >= 0),
  description NVARCHAR(MAX) NOT NULL DEFAULT N'',
  image NVARCHAR(100) NOT NULL DEFAULT N''
);
CREATE TABLE dbo.orders (
  id INT IDENTITY(1,1) PRIMARY KEY,
  order_date DATE NULL,
  delivery_date DATE NULL,
  pickup_point_id INT REFERENCES dbo.pickup_points(id),
  client_id INT REFERENCES dbo.users(id),
  code INT NOT NULL,
  status_id INT REFERENCES dbo.order_statuses(id)
);
CREATE TABLE dbo.order_items (
  order_id INT NOT NULL REFERENCES dbo.orders(id) ON DELETE CASCADE,
  product_id INT NOT NULL REFERENCES dbo.products(id) ON DELETE CASCADE,
  quantity INT NOT NULL CHECK (quantity > 0),
  CONSTRAINT PK_order_items PRIMARY KEY (order_id, product_id)
);
GO

SET IDENTITY_INSERT dbo.roles ON;
INSERT dbo.roles (id, name) VALUES (1, N'Администратор');
INSERT dbo.roles (id, name) VALUES (2, N'Менеджер');
INSERT dbo.roles (id, name) VALUES (3, N'Авторизированный клиент');
SET IDENTITY_INSERT dbo.roles OFF;

SET IDENTITY_INSERT dbo.users ON;
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (1, 1, N'Никифорова Весения Николаевна', N'94d5ous@gmail.com', N'uzWC67');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (2, 1, N'Сазонов Руслан Германович', N'uth4iz@mail.com', N'2L6KZG');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (3, 1, N'Одинцов Серафим Артёмович', N'5d4zbu@tutanota.com', N'rwVDh9');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (4, 2, N'Ситдикова Елена Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (5, 2, N'Ворсин Петр Евгеньевич', N'1qz4kw@mail.com', N'gynQMT');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (6, 2, N'Старикова Елена Павловна', N'4np6se@mail.com', N'AtnDjr');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (7, 3, N'Никифорова Анна Семеновна', N'yzls62@outlook.com', N'JlFRCZ');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (8, 3, N'Стелина Евгения Петровна', N'1diph5e@tutanota.com', N'8ntwUp');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (9, 3, N'Михайлюк Анна Вячеславовна', N'tjde7c@yahoo.com', N'YOyhfR');
INSERT dbo.users (id, role_id, full_name, login, password) VALUES (10, 3, N'Степанов Михаил Артёмович', N'wpmrc3do@tutanota.com', N'RSbvHv');
SET IDENTITY_INSERT dbo.users OFF;

INSERT dbo.categories (name) VALUES (N'Велосипед взрослый горный');
INSERT dbo.categories (name) VALUES (N'Велосипед городской взрослый');
INSERT dbo.categories (name) VALUES (N'Велосипед городской подростковый');
INSERT dbo.categories (name) VALUES (N'Велосипед детский горный');
INSERT dbo.categories (name) VALUES (N'Велосипед детский городской');

INSERT dbo.suppliers (name) VALUES (N'kari');
INSERT dbo.suppliers (name) VALUES (N'ВелоСтрана');
INSERT dbo.suppliers (name) VALUES (N'ПерспективаГрупп');
INSERT dbo.suppliers (name) VALUES (N'Скилс');
INSERT dbo.suppliers (name) VALUES (N'ЯндексМаркет');

INSERT dbo.manufacturers (name) VALUES (N'Aero');
INSERT dbo.manufacturers (name) VALUES (N'Fizard');
INSERT dbo.manufacturers (name) VALUES (N'NEXT');
INSERT dbo.manufacturers (name) VALUES (N'Shimano');
INSERT dbo.manufacturers (name) VALUES (N'Skill bike');
INSERT dbo.manufacturers (name) VALUES (N'Slash');
INSERT dbo.manufacturers (name) VALUES (N'kari');

INSERT dbo.pickup_points (address) VALUES (N'420151, г. Лесной, ул. Вишневая, 32');
INSERT dbo.pickup_points (address) VALUES (N'125061, г. Лесной, ул. Подгорная, 8');
INSERT dbo.pickup_points (address) VALUES (N'630370, г. Лесной, ул. Шоссейная, 24');
INSERT dbo.pickup_points (address) VALUES (N'400562, г. Лесной, ул. Зеленая, 32');
INSERT dbo.pickup_points (address) VALUES (N'614510, г. Лесной, ул. Маяковского, 47');
INSERT dbo.pickup_points (address) VALUES (N'410542, г. Лесной, ул. Светлая, 46');
INSERT dbo.pickup_points (address) VALUES (N'620839, г. Лесной, ул. Цветочная, 8');
INSERT dbo.pickup_points (address) VALUES (N'443890, г. Лесной, ул. Коммунистическая, 1');
INSERT dbo.pickup_points (address) VALUES (N'603379, г. Лесной, ул. Спортивная, 46');
INSERT dbo.pickup_points (address) VALUES (N'603721, г. Лесной, ул. Гоголя, 41');
INSERT dbo.pickup_points (address) VALUES (N'410172, г. Лесной, ул. Северная, 13');
INSERT dbo.pickup_points (address) VALUES (N'614611, г. Лесной, ул. Молодежная, 50');
INSERT dbo.pickup_points (address) VALUES (N'454311, г.Лесной, ул. Новая, 19');
INSERT dbo.pickup_points (address) VALUES (N'660007, г.Лесной, ул. Октябрьская, 19');
INSERT dbo.pickup_points (address) VALUES (N'603036, г. Лесной, ул. Садовая, 4');
INSERT dbo.pickup_points (address) VALUES (N'394060, г.Лесной, ул. Фрунзе, 43');
INSERT dbo.pickup_points (address) VALUES (N'410661, г. Лесной, ул. Школьная, 50');
INSERT dbo.pickup_points (address) VALUES (N'625590, г. Лесной, ул. Коммунистическая, 20');
INSERT dbo.pickup_points (address) VALUES (N'625683, г. Лесной, ул. 8 Марта');
INSERT dbo.pickup_points (address) VALUES (N'450983, г.Лесной, ул. Комсомольская, 26');
INSERT dbo.pickup_points (address) VALUES (N'394782, г. Лесной, ул. Чехова, 3');
INSERT dbo.pickup_points (address) VALUES (N'603002, г. Лесной, ул. Дзержинского, 28');
INSERT dbo.pickup_points (address) VALUES (N'450558, г. Лесной, ул. Набережная, 30');
INSERT dbo.pickup_points (address) VALUES (N'344288, г. Лесной, ул. Чехова, 1');
INSERT dbo.pickup_points (address) VALUES (N'614164, г.Лесной, ул. Степная, 30');
INSERT dbo.pickup_points (address) VALUES (N'394242, г. Лесной, ул. Коммунистическая, 43');
INSERT dbo.pickup_points (address) VALUES (N'660540, г. Лесной, ул. Солнечная, 25');
INSERT dbo.pickup_points (address) VALUES (N'125837, г. Лесной, ул. Шоссейная, 40');
INSERT dbo.pickup_points (address) VALUES (N'125703, г. Лесной, ул. Партизанская, 49');
INSERT dbo.pickup_points (address) VALUES (N'625283, г. Лесной, ул. Победы, 46');
INSERT dbo.pickup_points (address) VALUES (N'614753, г. Лесной, ул. Полевая, 35');
INSERT dbo.pickup_points (address) VALUES (N'426030, г. Лесной, ул. Маяковского, 44');
INSERT dbo.pickup_points (address) VALUES (N'450375, г. Лесной ул. Клубная, 44');
INSERT dbo.pickup_points (address) VALUES (N'625560, г. Лесной, ул. Некрасова, 12');
INSERT dbo.pickup_points (address) VALUES (N'630201, г. Лесной, ул. Комсомольская, 17');
INSERT dbo.pickup_points (address) VALUES (N'190949, г. Лесной, ул. Мичурина, 26');

/* id — столбец IDENTITY, поэтому явные значения требуют IDENTITY_INSERT:
   без него SQL Server отклоняет вставку и статусы остаются пустыми. */
SET IDENTITY_INSERT dbo.order_statuses ON;
INSERT dbo.order_statuses (id, name) VALUES (1, N'Новый');
INSERT dbo.order_statuses (id, name) VALUES (2, N'Завершен');
SET IDENTITY_INSERT dbo.order_statuses OFF;

INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'А112Т4', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 17" Черный (162-172 см)', N'шт.', 19775.00, (SELECT id FROM dbo.suppliers WHERE name = N'ВелоСтрана'), (SELECT id FROM dbo.manufacturers WHERE name = N'Slash'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 30, 15, N'Горный велосипед Slash Stream 27.5 (2025) – легкий и надежный компаньон для поездок по пересеченной местности. Мощные шатуны интенсивно передают усилия мышц на вал каретки.', N'1.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'G843H5', N'Велосипед взрослый горный Slash Stream 27.5 колеса (2025) 19" Синий (172-182 см)', N'шт.', 19791.00, (SELECT id FROM dbo.suppliers WHERE name = N'ВелоСтрана'), (SELECT id FROM dbo.manufacturers WHERE name = N'Slash'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 30, 9, N'В комплектацию включены дисковые механические тормоза RPT DSC-310. Особый упор разработчики рамы данной модели сделали на увеличение прочности мест наибольшей нагрузки.', N'2.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'D325D4', N'Велосипед городской подростковый серый', N'шт.', 9919.00, (SELECT id FROM dbo.suppliers WHERE name = N'ЯндексМаркет'), (SELECT id FROM dbo.manufacturers WHERE name = N'Shimano'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед городской подростковый'), 5, 12, N'Городской подростковый велосипед - идеальный выбор для активного образа жизни! Откройте для себя комфорт и свободу передвижения с нашим стильным городским велосипедом.', N'3.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'S432T5', N'Велосипед Skill Bike 3051, городской, 21 скорость, сталь, 29" колеса, черно-красный', N'шт.', 16442.00, (SELECT id FROM dbo.suppliers WHERE name = N'Скилс'), (SELECT id FROM dbo.manufacturers WHERE name = N'Skill bike'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед городской взрослый'), 15, 15, N'SKILL BIKE модель 3051 - горный велосипед на спицах, обеспечивающий уверенную и комфортную езду как по городским улицам, так и по горной местности.', N'4.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'F325D4', N'Велосипед Skillbike 3052, горный, складной, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17985.00, (SELECT id FROM dbo.suppliers WHERE name = N'Скилс'), (SELECT id FROM dbo.manufacturers WHERE name = N'Skill bike'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 18, 50, N'SKILL BIKE модель 3052 - велосипед складной, предназначен для тех, кто ценит комфорт, стиль и максимальную мобильность. Горный велосипед легко помещается в багажник и идеально подходит для активных поездок в городской суете.', N'5.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'G432G6', N'Велосипед Skill Bike 3053, горный, двухподвесный, рама 17 дюймов, колеса 26 дюймов, 21 скорость', N'шт.', 17621.00, (SELECT id FROM dbo.suppliers WHERE name = N'Скилс'), (SELECT id FROM dbo.manufacturers WHERE name = N'Skill bike'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 20, 0, N'SKILL BIKE модель 3053 - горный велосипед на литых дисках, имеет амортизаторы как на переднем, так и на заднем колесе.', N'6.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'H542F5', N'Велосипед MILANO M300, горный, для взрослых, 26", 7 скоростей', N'шт.', 13509.00, (SELECT id FROM dbo.suppliers WHERE name = N'ПерспективаГрупп'), (SELECT id FROM dbo.manufacturers WHERE name = N'NEXT'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 4, 5, N'Горный велосипед MILANO M300 с диаметром колес 26 дюйма подойдет для подростков и взрослых, без усилий позволит преодолевать любые непроходимые каменистые поверхности и зоны бездорожья.', N'7.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'C346F5', N'Горный велосипед скоростной, колёса 24", рама - 14", черно-красный', N'шт.', 15212.00, (SELECT id FROM dbo.suppliers WHERE name = N'ПерспективаГрупп'), (SELECT id FROM dbo.manufacturers WHERE name = N'Aero'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед детский горный'), 5, 4, N'Горный велосипед – это надежный и стильный выбор для любителей активного отдыха. Удобное седло из искусственной кожи и наличие подножки добавляют удобства во время поездок.', N'8.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'F256G6', N'26" Велосипед Fizard, 15" алюминий, дисковые тормоза, 21 скорость, серый', N'шт.', 15126.00, (SELECT id FROM dbo.suppliers WHERE name = N'ПерспективаГрупп'), (SELECT id FROM dbo.manufacturers WHERE name = N'Fizard'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед детский горный'), 25, 3, N'Горный велосипед Fizard — надёжный универсальный маунтинбайк для города и бездорожья.', N'9.jpg');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'J532V5', N'Велосипед двухколесный детский 14 дюймов, со светящимися колесами, черный', N'шт.', 6417.00, (SELECT id FROM dbo.suppliers WHERE name = N'kari'), (SELECT id FROM dbo.manufacturers WHERE name = N'kari'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед детский городской'), 8, 6, N'Велосипед двухколесный детский 14 дюймов от Kari - это надежный и безопасный транспорт для вашего ребенка.', N'10.jpg');

INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'M214K8', N'Велосипед взрослый горный Aero Peak 27.5, рама 19", 24 скорости, серый', N'шт.', 26490.00, (SELECT id FROM dbo.suppliers WHERE name = N'ВелоСтрана'), (SELECT id FROM dbo.manufacturers WHERE name = N'Aero'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед взрослый горный'), 10, 8, N'Горный велосипед Aero Peak на 27.5 колесах с алюминиевой рамой и дисковыми тормозами. Подходит для города и легкого бездорожья.', N'');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'T365R2', N'Велосипед городской взрослый NEXT City 28, рама 18", 7 скоростей, бордовый', N'шт.', 21900.00, (SELECT id FROM dbo.suppliers WHERE name = N'ПерспективаГрупп'), (SELECT id FROM dbo.manufacturers WHERE name = N'NEXT'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед городской взрослый'), 20, 4, N'Городской велосипед NEXT City с закрытой цепью и багажником. Рассчитан на ежедневные поездки по асфальту.', N'');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'B478L3', N'Велосипед детский горный Fizard Kids 20, 6 скоростей, синий', N'шт.', 12350.00, (SELECT id FROM dbo.suppliers WHERE name = N'Скилс'), (SELECT id FROM dbo.manufacturers WHERE name = N'Fizard'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед детский горный'), 5, 0, N'Детский горный велосипед Fizard Kids на 20 колесах для детей 7-10 лет. Оснащен скоростями и ручными тормозами.', N'');
INSERT dbo.products (article, name, unit, price, supplier_id, manufacturer_id, category_id, discount, stock, description, image) VALUES (N'R529N6', N'Велосипед городской подростковый Shimano Urban 24, 7 скоростей, белый', N'шт.', 14990.00, (SELECT id FROM dbo.suppliers WHERE name = N'ЯндексМаркет'), (SELECT id FROM dbo.manufacturers WHERE name = N'Shimano'), (SELECT id FROM dbo.categories WHERE name = N'Велосипед городской подростковый'), 0, 11, N'Подростковый городской велосипед Shimano Urban на 24 колесах. Легкая рама, мягкое седло, крылья в комплекте.', N'');

SET IDENTITY_INSERT dbo.orders ON;
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (1, N'2023-02-27', N'2023-04-20', 1, (SELECT id FROM dbo.users WHERE full_name = N'Степанов Михаил Артёмович'), 901, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (1, (SELECT id FROM dbo.products WHERE article = N'А112Т4'), 2);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (1, (SELECT id FROM dbo.products WHERE article = N'G843H5'), 2);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (2, N'2022-09-28', N'2023-04-21', 11, (SELECT id FROM dbo.users WHERE full_name = N'Никифорова Весения Николаевна'), 902, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (2, (SELECT id FROM dbo.products WHERE article = N'G843H5'), 1);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (2, (SELECT id FROM dbo.products WHERE article = N'А112Т4'), 1);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (3, N'2023-03-21', N'2023-04-22', 2, (SELECT id FROM dbo.users WHERE full_name = N'Сазонов Руслан Германович'), 903, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (3, (SELECT id FROM dbo.products WHERE article = N'D325D4'), 10);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (3, (SELECT id FROM dbo.products WHERE article = N'S432T5'), 10);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (4, N'2023-02-20', N'2023-04-23', 11, (SELECT id FROM dbo.users WHERE full_name = N'Одинцов Серафим Артёмович'), 904, (SELECT id FROM dbo.order_statuses WHERE name = N'Завершен'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (4, (SELECT id FROM dbo.products WHERE article = N'F325D4'), 5);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (4, (SELECT id FROM dbo.products WHERE article = N'D325D4'), 4);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (5, N'2023-03-17', N'2023-04-24', 2, (SELECT id FROM dbo.users WHERE full_name = N'Степанов Михаил Артёмович'), 905, (SELECT id FROM dbo.order_statuses WHERE name = N'Завершен'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (5, (SELECT id FROM dbo.products WHERE article = N'G432G6'), 20);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (5, (SELECT id FROM dbo.products WHERE article = N'H542F5'), 20);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (6, N'2023-03-01', N'2023-04-25', 15, (SELECT id FROM dbo.users WHERE full_name = N'Никифорова Весения Николаевна'), 906, (SELECT id FROM dbo.order_statuses WHERE name = N'Завершен'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (6, (SELECT id FROM dbo.products WHERE article = N'А112Т4'), 2);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (6, (SELECT id FROM dbo.products WHERE article = N'G843H5'), 2);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (7, NULL, N'2023-04-26', 3, (SELECT id FROM dbo.users WHERE full_name = N'Сазонов Руслан Германович'), 907, (SELECT id FROM dbo.order_statuses WHERE name = N'Завершен'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (7, (SELECT id FROM dbo.products WHERE article = N'C346F5'), 3);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (7, (SELECT id FROM dbo.products WHERE article = N'F256G6'), 3);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (8, N'2023-03-31', N'2023-04-27', 19, (SELECT id FROM dbo.users WHERE full_name = N'Одинцов Серафим Артёмович'), 908, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (8, (SELECT id FROM dbo.products WHERE article = N'F325D4'), 1);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (8, (SELECT id FROM dbo.products WHERE article = N'G432G6'), 1);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (9, N'2023-04-02', N'2023-04-28', 5, (SELECT id FROM dbo.users WHERE full_name = N'Степанов Михаил Артёмович'), 909, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (9, (SELECT id FROM dbo.products WHERE article = N'J532V5'), 5);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (9, (SELECT id FROM dbo.products WHERE article = N'F256G6'), 1);
INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, client_id, code, status_id) VALUES (10, N'2023-04-03', N'2023-04-29', 19, (SELECT id FROM dbo.users WHERE full_name = N'Степанов Михаил Артёмович'), 910, (SELECT id FROM dbo.order_statuses WHERE name = N'Новый'));
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (10, (SELECT id FROM dbo.products WHERE article = N'F256G6'), 5);
INSERT dbo.order_items (order_id, product_id, quantity) VALUES (10, (SELECT id FROM dbo.products WHERE article = N'J532V5'), 5);

SET IDENTITY_INSERT dbo.orders OFF;
DBCC CHECKIDENT ('dbo.orders', RESEED, 10);
GO

/* Представление для расчёта цены со скидкой */
CREATE OR ALTER VIEW dbo.v_products AS
SELECT p.id, p.article, p.name, p.unit, p.price, p.discount,
       CAST(ROUND(p.price * (1 - p.discount / 100.0), 0) AS DECIMAL(18,2)) AS final_price,
       p.stock, p.description, p.image,
       c.name AS category, m.name AS manufacturer, s.name AS supplier,
       c.id AS category_id
FROM dbo.products p
LEFT JOIN dbo.categories c ON c.id = p.category_id
LEFT JOIN dbo.manufacturers m ON m.id = p.manufacturer_id
LEFT JOIN dbo.suppliers s ON s.id = p.supplier_id;
GO

SELECT 'products' AS table_name, COUNT(*) AS total FROM dbo.products
UNION ALL SELECT 'orders', COUNT(*) FROM dbo.orders
UNION ALL SELECT 'order_items', COUNT(*) FROM dbo.order_items
UNION ALL SELECT 'users', COUNT(*) FROM dbo.users
UNION ALL SELECT 'pickup_points', COUNT(*) FROM dbo.pickup_points;
GO
