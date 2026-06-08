IF DB_ID(N'diagnostika_m_store') IS NULL
BEGIN
    CREATE DATABASE [diagnostika_m_store];
END;
GO

USE [diagnostika_m_store];
GO

IF OBJECT_ID(N'dbo.roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.roles (
        id INT NOT NULL PRIMARY KEY,
        name NVARCHAR(100) NOT NULL UNIQUE
    );
END;
GO

IF OBJECT_ID(N'dbo.users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.users (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        role_id INT NOT NULL,
        full_name NVARCHAR(255) NOT NULL,
        email NVARCHAR(255) NOT NULL UNIQUE,
        login NVARCHAR(100) NOT NULL UNIQUE,
        password_hash NVARCHAR(255) NOT NULL,
        phone NVARCHAR(50) NOT NULL,
        created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT fk_users_roles
            FOREIGN KEY (role_id) REFERENCES dbo.roles(id)
            ON UPDATE CASCADE
            ON DELETE NO ACTION
    );
END;
GO

IF OBJECT_ID(N'dbo.categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.categories (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        name NVARCHAR(150) NOT NULL UNIQUE,
        description NVARCHAR(MAX) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.products (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        category_id INT NOT NULL,
        name NVARCHAR(255) NOT NULL UNIQUE,
        description NVARCHAR(MAX) NULL,
        characteristics NVARCHAR(MAX) NULL,
        price DECIMAL(12, 2) NOT NULL DEFAULT 0,
        quantity INT NOT NULL DEFAULT 0,
        image NVARCHAR(255) NULL,
        created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT fk_products_categories
            FOREIGN KEY (category_id) REFERENCES dbo.categories(id)
            ON UPDATE CASCADE
            ON DELETE NO ACTION
    );
END;
GO

IF OBJECT_ID(N'dbo.orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.orders (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        user_id INT NOT NULL,
        status NVARCHAR(50) NOT NULL DEFAULT N'Новый',
        delivery_address NVARCHAR(500) NOT NULL DEFAULT N'',
        payment_method NVARCHAR(100) NOT NULL DEFAULT N'Наличными при получении',
        items_price DECIMAL(12, 2) NOT NULL DEFAULT 0,
        delivery_price DECIMAL(12, 2) NOT NULL DEFAULT 0,
        insurance_enabled BIT NOT NULL DEFAULT 0,
        insurance_price DECIMAL(12, 2) NOT NULL DEFAULT 0,
        total_price DECIMAL(12, 2) NOT NULL DEFAULT 0,
        created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
        CONSTRAINT fk_orders_users
            FOREIGN KEY (user_id) REFERENCES dbo.users(id)
            ON UPDATE CASCADE
            ON DELETE NO ACTION
    );
END;
GO

IF COL_LENGTH(N'dbo.orders', N'delivery_address') IS NULL
    ALTER TABLE dbo.orders ADD delivery_address NVARCHAR(500) NOT NULL DEFAULT N'';
IF COL_LENGTH(N'dbo.orders', N'payment_method') IS NULL
    ALTER TABLE dbo.orders ADD payment_method NVARCHAR(100) NOT NULL DEFAULT N'Наличными при получении';
IF COL_LENGTH(N'dbo.orders', N'items_price') IS NULL
    ALTER TABLE dbo.orders ADD items_price DECIMAL(12, 2) NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.orders', N'delivery_price') IS NULL
    ALTER TABLE dbo.orders ADD delivery_price DECIMAL(12, 2) NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.orders', N'insurance_enabled') IS NULL
    ALTER TABLE dbo.orders ADD insurance_enabled BIT NOT NULL DEFAULT 0;
IF COL_LENGTH(N'dbo.orders', N'insurance_price') IS NULL
    ALTER TABLE dbo.orders ADD insurance_price DECIMAL(12, 2) NOT NULL DEFAULT 0;
GO

UPDATE dbo.orders
SET status = N'Доставлен'
WHERE status = N'Выполнен';

UPDATE dbo.orders
SET status = N'Подтвержден'
WHERE status = N'В обработке';

UPDATE dbo.orders
SET status = N'В доставке'
WHERE status = N'Передан в доставку';
GO

IF OBJECT_ID(N'dbo.order_items', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.order_items (
        id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        order_id INT NOT NULL,
        product_id INT NOT NULL,
        quantity INT NOT NULL,
        price DECIMAL(12, 2) NOT NULL,
        CONSTRAINT fk_order_items_orders
            FOREIGN KEY (order_id) REFERENCES dbo.orders(id)
            ON UPDATE CASCADE
            ON DELETE CASCADE,
        CONSTRAINT fk_order_items_products
            FOREIGN KEY (product_id) REFERENCES dbo.products(id)
            ON UPDATE CASCADE
            ON DELETE NO ACTION
    );
END;
GO

MERGE dbo.roles AS target
USING (VALUES
    (1, N'Администратор'),
    (2, N'Пользователь'),
    (3, N'Менеджер заказов'),
    (4, N'Сборщик'),
    (5, N'Курьер')
) AS source (id, name)
ON target.id = source.id
WHEN MATCHED THEN
    UPDATE SET name = source.name
WHEN NOT MATCHED THEN
    INSERT (id, name) VALUES (source.id, source.name);
GO

MERGE dbo.categories AS target
USING (VALUES
    (N'Интроскопы', N'Рентгенотелевизионные установки для досмотра багажа и грузов.'),
    (N'Металлодетекторы', N'Стационарные и переносные средства обнаружения металлических предметов.'),
    (N'Досмотровые комплексы', N'Комплексные решения для контроля транспорта и объектов.'),
    (N'Детекторы опасных веществ', N'Оборудование для обнаружения взрывчатых, наркотических и токсичных веществ.')
) AS source (name, description)
ON target.name = source.name
WHEN MATCHED THEN
    UPDATE SET description = source.description
WHEN NOT MATCHED THEN
    INSERT (name, description) VALUES (source.name, source.description);
GO

DECLARE @introscopes INT = (SELECT id FROM dbo.categories WHERE name = N'Интроскопы');
DECLARE @metalDetectors INT = (SELECT id FROM dbo.categories WHERE name = N'Металлодетекторы');
DECLARE @inspectionComplexes INT = (SELECT id FROM dbo.categories WHERE name = N'Досмотровые комплексы');
DECLARE @dangerDetectors INT = (SELECT id FROM dbo.categories WHERE name = N'Детекторы опасных веществ');

MERGE dbo.products AS target
USING (VALUES
    (
        @introscopes,
        N'ТС-СКАН 6040',
        N'Интроскоп для досмотра ручной клади, посылок и багажа на входных группах.',
        N'Размер туннеля 600x400 мм; цветное изображение; архив снимков; рабочее место оператора.',
        CAST(1450000.00 AS DECIMAL(12,2)),
        5,
        N'ts-scan-6040.jpg'
    ),
    (
        @introscopes,
        N'ТС-СКАН 5232',
        N'Компактная рентгенотелевизионная установка для малогабаритных предметов.',
        N'Размер туннеля 520x320 мм; высокая детализация; режимы улучшения изображения.',
        CAST(1180000.00 AS DECIMAL(12,2)),
        4,
        N'ts-scan-5232.jpg'
    ),
    (
        @introscopes,
        N'ТС-СКАН 6575',
        N'Интроскоп увеличенного формата для досмотра крупного багажа и коробов.',
        N'Размер туннеля 650x750 мм; усиленная транспортерная лента; автоматическое сохранение изображений.',
        CAST(1950000.00 AS DECIMAL(12,2)),
        3,
        N'ts-scan-6575.jpg'
    ),
    (
        @metalDetectors,
        N'КАЛАН-2М',
        N'Арочный металлодетектор для контроля прохода посетителей и персонала.',
        N'Многозонное обнаружение; световая индикация; настройка чувствительности; счетчик проходов.',
        CAST(385000.00 AS DECIMAL(12,2)),
        8,
        N'kalan-2m.jpg'
    ),
    (
        @dangerDetectors,
        N'М-ИОН',
        N'Портативный детектор следовых количеств опасных веществ.',
        N'Ионная мобильность; быстрый анализ проб; автономная работа; память результатов.',
        CAST(760000.00 AS DECIMAL(12,2)),
        6,
        N'm-ion.jpg'
    ),
    (
        @inspectionComplexes,
        N'ПОРТАЛ-АВТО',
        N'Досмотровый комплекс для контроля автотранспорта на режимных объектах.',
        N'Портальная конструкция; видеонаблюдение; интеграция с постом охраны; журнал событий.',
        CAST(3250000.00 AS DECIMAL(12,2)),
        2,
        N'portal-auto.jpg'
    ),
    (
        @introscopes,
        N'ТС-СКАН 100100',
        N'Рентгенотелевизионная установка для досмотра крупногабаритного багажа и грузов.',
        N'Увеличенный досмотровый туннель; цветное изображение; архивирование снимков; рабочее место оператора.',
        CAST(2650000.00 AS DECIMAL(12,2)),
        2,
        N'ts-scan-100100.jpg'
    ),
    (
        @introscopes,
        N'ТС-СКАН 40113 БП',
        N'Компактная установка для досмотра писем, небольших посылок и ручной клади.',
        N'Компактное исполнение; детализированное изображение; режимы обработки снимка; удобное размещение на посту.',
        CAST(1760000.00 AS DECIMAL(12,2)),
        4,
        N'ts-scan-40113-bp.jpg'
    ),
    (
        @introscopes,
        N'ТС-СКАН 150180',
        N'Интроскоп для контроля крупногабаритных грузов на объектах с повышенными требованиями безопасности.',
        N'Туннель увеличенного размера; усиленный транспортер; сохранение изображений; операторский пульт.',
        CAST(4850000.00 AS DECIMAL(12,2)),
        1,
        N'ts-scan-150180.jpg'
    ),
    (
        @metalDetectors,
        N'КАЛАН-3',
        N'Арочный металлодетектор для организации контролируемого прохода посетителей.',
        N'Многозонное обнаружение; световая и звуковая индикация; настройка чувствительности; счетчик проходов.',
        CAST(475000.00 AS DECIMAL(12,2)),
        6,
        N'kalan-3.jpg'
    ),
    (
        @dangerDetectors,
        N'ДИАНОН',
        N'Портативный детектор для выявления опасных веществ и оперативной проверки проб.',
        N'Быстрый анализ; автономная работа; переносное исполнение; сохранение результатов проверки.',
        CAST(890000.00 AS DECIMAL(12,2)),
        5,
        N'dianon.jpg'
    ),
    (
        @dangerDetectors,
        N'П-ИОН',
        N'Переносной детектор следовых количеств опасных веществ для досмотровых мероприятий.',
        N'Компактное исполнение; оперативный анализ; автономное питание; удобство работы на выезде.',
        CAST(820000.00 AS DECIMAL(12,2)),
        5,
        N'p-ion.jpg'
    )
) AS source (category_id, name, description, characteristics, price, quantity, image)
ON target.name = source.name
WHEN MATCHED THEN
    UPDATE SET
        category_id = source.category_id,
        description = source.description,
        characteristics = source.characteristics,
        price = source.price,
        quantity = source.quantity,
        image = source.image
WHEN NOT MATCHED THEN
    INSERT (category_id, name, description, characteristics, price, quantity, image)
    VALUES (source.category_id, source.name, source.description, source.characteristics, source.price, source.quantity, source.image);
GO

SELECT
    DB_NAME() AS database_name,
    (SELECT COUNT(*) FROM dbo.roles) AS roles_count,
    (SELECT COUNT(*) FROM dbo.categories) AS categories_count,
    (SELECT COUNT(*) FROM dbo.products) AS products_count;
GO
