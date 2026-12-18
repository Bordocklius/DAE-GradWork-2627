from sqlalchemy import text

from database import engine


def test_connection():
    try:
        with engine.connect() as connection:

            result = connection.execute(
                text("""
                    SELECT
                        DB_NAME() AS database_name,
                        SCHEMA_NAME() AS default_schema,
                        @@SERVERNAME AS server_name
                """)
            )

            row = result.mappings().one()

            print("Database connection successful!")
            print(f"Database: {row['database_name']}")
            print(f"Default schema: {row['default_schema']}")
            print(f"Server: {row['server_name']}")

    except Exception as e:
        print("Database connection failed!")
        print(e)


if __name__ == "__main__":
    test_connection()