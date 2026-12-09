"""Generate database.sql for SQL Server from the verified import data.

Run: python tools/generate_sql.py
"""

from __future__ import annotations

import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PY_ROOT = ROOT.parent / "bikeshop"
sys.path.insert(0, str(PY_ROOT))

from core import seed_data  # noqa: E402


def q(value: str | None) -> str:
    if value is None:
        return "NULL"
    return "N'" + str(value).replace("'", "''") + "'"


def main() -> None:
    lines: list[str] = []
    w = lines.append

    w("/* ------------------------------------------------------------------")
    w("   ВелосипедДрайв — скрипт базы данных SQL Server")
    w("   Создаётся из файлов импорта задания модуля 1.")
    w("   Запуск: sqlcmd -S .\\SQLEXPRESS -E -C -i database.sql")
    w("   ------------------------------------------------------------------ */")
    w("")
    w("IF DB_ID(N'bikeshop') IS NULL CREATE DATABASE bikeshop;")
    w("GO")
    w("USE bikeshop;")
    w("GO")
    w("")
    w("/* Очистка при повторном запуске */")
    w("IF OBJECT_ID(N'dbo.order_items', N'U') IS NOT NULL DROP TABLE dbo.order_items;")
    w("IF OBJECT_ID(N'dbo.orders', N'U') IS NOT NULL DROP TABLE dbo.orders;")
    w("IF OBJECT_ID(N'dbo.products', N'U') IS NOT NULL DROP TABLE dbo.products;")
    w("IF OBJECT_ID(N'dbo.order_statuses', N'U') IS NOT NULL DROP TABLE dbo.order_statuses;")
    w("IF OBJECT_ID(N'dbo.pickup_points', N'U') IS NOT NULL DROP TABLE dbo.pickup_points;")
    w("IF OBJECT_ID(N'dbo.manufacturers', N'U') IS NOT NULL DROP TABLE dbo.manufacturers;")
    w("IF OBJECT_ID(N'dbo.suppliers', N'U') IS NOT NULL DROP TABLE dbo.suppliers;")
    w("IF OBJECT_ID(N'dbo.categories', N'U') IS NOT NULL DROP TABLE dbo.categories;")
    w("IF OBJECT_ID(N'dbo.users', N'U') IS NOT NULL DROP TABLE dbo.users;")
    w("IF OBJECT_ID(N'dbo.roles', N'U') IS NOT NULL DROP TABLE dbo.roles;")
    w("GO")
    w("")
    w("CREATE TABLE dbo.roles (")
    w("  id   INT IDENTITY(1,1) PRIMARY KEY,")
    w("  name NVARCHAR(50) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.users (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY,")
    w("  role_id INT NOT NULL REFERENCES dbo.roles(id),")
    w("  full_name NVARCHAR(150) NOT NULL,")
    w("  login NVARCHAR(150) NOT NULL UNIQUE,")
    w("  password NVARCHAR(100) NOT NULL")
    w(");")
    w("CREATE TABLE dbo.categories (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.suppliers (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.manufacturers (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(150) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.pickup_points (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY, address NVARCHAR(300) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.order_statuses (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY, name NVARCHAR(50) NOT NULL UNIQUE")
    w(");")
    w("CREATE TABLE dbo.products (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY,")
    w("  article NVARCHAR(30) NOT NULL UNIQUE,")
    w("  name NVARCHAR(500) NOT NULL,")
    w("  unit NVARCHAR(20) NOT NULL DEFAULT N'шт.',")
    w("  price DECIMAL(18,2) NOT NULL CHECK (price >= 0),")
    w("  supplier_id INT REFERENCES dbo.suppliers(id),")
    w("  manufacturer_id INT REFERENCES dbo.manufacturers(id),")
    w("  category_id INT REFERENCES dbo.categories(id),")
    w("  discount INT NOT NULL DEFAULT 0 CHECK (discount BETWEEN 0 AND 100),")
    w("  stock INT NOT NULL DEFAULT 0 CHECK (stock >= 0),")
    w("  description NVARCHAR(MAX) NOT NULL DEFAULT N'',")
    w("  image NVARCHAR(100) NOT NULL DEFAULT N''")
    w(");")
    w("CREATE TABLE dbo.orders (")
    w("  id INT IDENTITY(1,1) PRIMARY KEY,")
    w("  order_date DATE NULL,")
    w("  delivery_date DATE NULL,")
    w("  pickup_point_id INT REFERENCES dbo.pickup_points(id),")
    w("  client_id INT REFERENCES dbo.users(id),")
    w("  code INT NOT NULL,")
    w("  status_id INT REFERENCES dbo.order_statuses(id)")
    w(");")
    w("CREATE TABLE dbo.order_items (")
    w("  order_id INT NOT NULL REFERENCES dbo.orders(id) ON DELETE CASCADE,")
    w("  product_id INT NOT NULL REFERENCES dbo.products(id) ON DELETE CASCADE,")
    w("  quantity INT NOT NULL CHECK (quantity > 0),")
    w("  CONSTRAINT PK_order_items PRIMARY KEY (order_id, product_id)")
    w(");")
    w("GO")
    w("")

    # Справочники
    w("SET IDENTITY_INSERT dbo.roles ON;")
    for i, name in enumerate(("Администратор", "Менеджер", "Авторизированный клиент"), 1):
        w(f"INSERT dbo.roles (id, name) VALUES ({i}, {q(name)});")
    w("SET IDENTITY_INSERT dbo.roles OFF;")
    w("")

    roles = {name: i for i, name in enumerate(("Администратор", "Менеджер", "Авторизированный клиент"), 1)}
    w("SET IDENTITY_INSERT dbo.users ON;")
    for i, (role, fio, login, password) in enumerate(seed_data.USERS, 1):
        w(f"INSERT dbo.users (id, role_id, full_name, login, password) "
          f"VALUES ({i}, {roles[role]}, {q(fio)}, {q(login)}, {q(password)});")
    w("SET IDENTITY_INSERT dbo.users OFF;")
    w("")

    for table, values in (
        ("categories", sorted({p["category"] for p in seed_data.PRODUCTS})),
        ("suppliers", sorted({p["supplier"] for p in seed_data.PRODUCTS})),
        ("manufacturers", sorted({p["manufacturer"] for p in seed_data.PRODUCTS})),
    ):
        for value in values:
            w(f"INSERT dbo.{table} (name) VALUES ({q(value)});")
        w("")

    for address in seed_data.PICKUP_POINTS:
        w(f"INSERT dbo.pickup_points (address) VALUES ({q(address)});")
    w("")
    for i, name in enumerate(("Новый", "Завершен"), 1):
        w(f"INSERT dbo.order_statuses (id, name) VALUES ({i}, {q(name)});")
    w("")

    for item in seed_data.PRODUCTS:
        values = (
            f"{q(item['article'])}, {q(item['name'])}, {q(item['unit'])}, {item['price']:.2f}, "
            f"(SELECT id FROM dbo.suppliers WHERE name = {q(item['supplier'])}), "
            f"(SELECT id FROM dbo.manufacturers WHERE name = {q(item['manufacturer'])}), "
            f"(SELECT id FROM dbo.categories WHERE name = {q(item['category'])}), "
            f"{item['discount']}, {item['stock']}, {q(item['description'])}, {q(item['image'])}"
        )
        w(f"INSERT dbo.products (article, name, unit, price, supplier_id, "
          f"manufacturer_id, category_id, discount, stock, description, image) "
          f"VALUES ({values});")
    w("")

    w("SET IDENTITY_INSERT dbo.orders ON;")
    for order in seed_data.ORDERS:
        date_value = "NULL" if order["order_date"] is None else q(order["order_date"])
        values = (
            f"{order['number']}, {date_value}, {q(order['delivery_date'])}, "
            f"{order['pickup']}, (SELECT id FROM dbo.users WHERE full_name = {q(order['client'])}), "
            f"{order['code']}, (SELECT id FROM dbo.order_statuses WHERE name = {q(order['status'].strip())})"
        )
        w(f"INSERT dbo.orders (id, order_date, delivery_date, pickup_point_id, "
          f"client_id, code, status_id) VALUES ({values});")
        for article, quantity in order["items"]:
            w(f"INSERT dbo.order_items (order_id, product_id, quantity) VALUES "
              f"({order['number']}, (SELECT id FROM dbo.products WHERE article = {q(article)}), {quantity});")
    w("")
    w("SET IDENTITY_INSERT dbo.orders OFF;")
    w(f"DBCC CHECKIDENT ('dbo.orders', RESEED, {max(o['number'] for o in seed_data.ORDERS)});")
    w("GO")
    w("")

    w("/* Представление для расчёта цены со скидкой */")
    w("CREATE OR ALTER VIEW dbo.v_products AS")
    w("SELECT p.id, p.article, p.name, p.unit, p.price, p.discount,")
    w("       CAST(ROUND(p.price * (1 - p.discount / 100.0), 0) AS DECIMAL(18,2)) AS final_price,")
    w("       p.stock, p.description, p.image,")
    w("       c.name AS category, m.name AS manufacturer, s.name AS supplier,")
    w("       c.id AS category_id")
    w("FROM dbo.products p")
    w("LEFT JOIN dbo.categories c ON c.id = p.category_id")
    w("LEFT JOIN dbo.manufacturers m ON m.id = p.manufacturer_id")
    w("LEFT JOIN dbo.suppliers s ON s.id = p.supplier_id;")
    w("GO")
    w("")
    w("SELECT 'products' AS table_name, COUNT(*) AS total FROM dbo.products")
    w("UNION ALL SELECT 'orders', COUNT(*) FROM dbo.orders")
    w("UNION ALL SELECT 'order_items', COUNT(*) FROM dbo.order_items")
    w("UNION ALL SELECT 'users', COUNT(*) FROM dbo.users")
    w("UNION ALL SELECT 'pickup_points', COUNT(*) FROM dbo.pickup_points;")
    w("GO")

    out = ROOT / "database.sql"
    out.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("written", out, len(lines), "lines")


if __name__ == "__main__":
    main()
