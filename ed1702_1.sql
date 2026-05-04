CREATE TABLE IF NOT EXISTS Product(
	id SERIAL PRIMARY KEY NOT NULL,
	name VARCHAR(64) DEFAULT '',
	ed VARCHAR(32) DEFAULT ''
);

CREATE TABLE IF NOT EXISTS Client(
	id SERIAL PRIMARY KEY NOT NULL,
	name VARCHAR(64) DEFAULT '',
	address VARCHAR(256) DEFAULT '',
	phone VARCHAR(32) DEFAULT '+--'
);

CREATE TABLE IF NOT EXISTS Futura(
	id SERIAL PRIMARY KEY NOT NULL,
	id_client INT NOT NULL,
	reg_date DATE DEFAULT CURRENT_DATE,
	total_sum INT DEFAULT 0
);

CREATE TABLE IF NOT EXISTS FuturaInfo(
	id SERIAL PRIMARY KEY NOT NULL,
	id_futura INT,
	id_product INT NOT NULL,
	quantity INT DEFAULT 0,
	price INT 
);

CREATE OR REPLACE FUNCTION insert_futura_info() RETURNS TRIGGER AS $ad_fi_trigger$
	BEGIN
		UPDATE Futura SET total_sum = total_sum + NEW.quantity * NEW.price
		WHERE Futura.id = NEW.id_futura;
		RETURN NULL;
	END
$ad_fi_trigger$ LANGUAGE plpgsql;

CREATE OR REPLACE FUNCTION delete_futura_info() RETURNS TRIGGER AS $del_fi_trigger$
	BEGIN
		UPDATE futura SET total_sum = total_sum - OLD.quantity * OLD.price
		WHERE futura.id=OLD.id_futura;
		RETURN NULL;
	END
$del_fi_trigger$ LANGUAGE plpgsql;

CREATE TRIGGER ins_futura_info AFTER INSERT ON FuturaInfo
	FOR EACH ROW EXECUTE PROCEDURE insert_futura_info();

CREATE TRIGGER del_futura_info AFTER DELETE ON FuturaInfo
	FOR EACH ROW EXECUTE PROCEDURE delete_futura_info();

ALTER TABLE Futura 
ADD CONSTRAINT fk_futura_client 
FOREIGN KEY (id_client) REFERENCES Client(id) 
ON DELETE CASCADE;

ALTER TABLE FuturaInfo 
ADD CONSTRAINT fk_futurainfo_futura 
FOREIGN KEY (id_futura) REFERENCES Futura(id) 
ON DELETE CASCADE;

ALTER TABLE FuturaInfo 
ADD CONSTRAINT fk_futurainfo_product 
FOREIGN KEY (id_product) REFERENCES Product(id) 
ON DELETE RESTRICT;

INSERT INTO Product (name, ed) VALUES 
    ('Ноутбук Lenovo IdeaPad', 'шт'),
    ('Мышь компьютерная', 'шт'),
    ('Клавиатура механическая', 'шт'),
    ('Монитор 24" Samsung', 'шт'),
    ('Наушники Sony', 'шт'),
    ('Веб-камера Logitech', 'шт'),
    ('Внешний SSD 1TB', 'шт'),
    ('USB-флешка 64GB', 'шт'),
    ('Провод HDMI', 'шт'),
    ('Блок питания 500W', 'шт');

INSERT INTO Client (name, address, phone) VALUES 
    ('Антон Петров', 'ул. Ленина, д.15, кв.45', '+7-901-123-45-67'),
    ('Елена Смирнова', 'пр. Мира, д.8, кв.12', '+7-902-234-56-78'),
    ('Иван Козлов', 'ул. Гагарина, д.23', '+7-903-345-67-89'),
    ('Мария Иванова', 'ул. Пушкина, д.10, кв.5', '+7-904-456-78-90'),
    ('Дмитрий Соколов', 'ул. Лермонтова, д.5', '+7-905-567-89-01'),
    ('Ольга Новикова', 'пр. Вернадского, д.12, кв.32', '+7-906-678-90-12'),
    ('Павел Морозов', 'ул. Чехова, д.7', '+7-907-789-01-23'),
    ('Анастасия Волкова', 'ул. Толстого, д.18, кв.8', '+7-908-890-12-34'),
    ('Сергей Лебедев', 'пр. Кирова, д.3', '+7-909-901-23-45'),
    ('Татьяна Егорова', 'ул. Некрасова, д.44, кв.21', '+7-910-012-34-56');

INSERT INTO Futura (id_client, reg_date, total_sum) VALUES 
    (1, '2024-01-15', 0),
    (1, '2024-02-20', 0),
    (2, '2024-01-10', 0),
    (3, '2024-03-05', 0),
    (4, '2024-02-28', 0),
    (5, '2024-01-25', 0),
    (2, '2024-03-15', 0),
    (6, '2024-02-10', 0),
    (7, '2024-03-20', 0),
    (8, '2024-01-30', 0),
    (9, '2024-02-15', 0),
    (10, '2024-03-25', 0),
    (3, '2024-01-18', 0),
    (4, '2024-03-01', 0),
    (5, '2024-02-05', 0);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (1, 1, 1, 45000),
    (1, 2, 2, 1500);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (2, 3, 1, 3500),
    (2, 4, 1, 18000),
    (2, 5, 1, 5000);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (3, 6, 1, 3000),
    (3, 7, 1, 8000);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (4, 8, 3, 800),
    (4, 9, 2, 500),
    (4, 10, 1, 3500);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (5, 1, 1, 47000);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (6, 2, 1, 1200),
    (6, 3, 1, 3200);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (7, 4, 2, 16500),
    (7, 5, 1, 4000);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (8, 9, 3, 450),
    (8, 10, 1, 3800);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (9, 6, 2, 2900);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (10, 7, 1, 7500),
    (10, 8, 4, 750);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (11, 1, 1, 52000),
    (11, 2, 1, 1800),
    (11, 5, 1, 6000);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (12, 3, 1, 4000),
    (12, 4, 1, 19500);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (13, 9, 5, 400);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (14, 10, 2, 3400),
    (14, 6, 1, 2800);

INSERT INTO FuturaInfo (id_futura, id_product, quantity, price) VALUES 
    (15, 2, 2, 1100),
    (15, 8, 2, 650);

SELECT f.id, c.name, f.reg_date, f.total_sum 
FROM Futura f
JOIN Client c ON f.id_client = c.id
ORDER BY f.id;

SELECT 
    f.id AS order_id,
    c.name AS client,
    p.name AS product,
    fi.quantity,
    fi.price,
    fi.quantity * fi.price AS line_total
FROM FuturaInfo fi
JOIN Futura f ON fi.id_futura = f.id
JOIN Client c ON f.id_client = c.id
JOIN Product p ON fi.id_product = p.id
WHERE f.id = 1;