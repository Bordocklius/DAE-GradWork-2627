const { Sequelize } = require('sequelize');

const SQLSERVER_CONNECTION_STRING =
    "Driver={ODBC Driver 18 for SQL Server};" +
    "Server=(localdb)\\LocalDB;" +
    "Database=Gradwork2627;" +
    "Trusted_Connection=yes;" +
    "Encrypt=yes;" +
    "TrustServerCertificate=no;";

const dialectModule = require('msnodesqlv8/lib/sequelize');

const sequelize = new Sequelize({
    dialect: 'mssql',
    dialectModule: dialectModule,

    dialectOptions: {
        options: {
            driver: 'ODBC Driver 18 for SQL Server',
            connectionString: SQLSERVER_CONNECTION_STRING,
            trustedConnection: true
        }
    },

    logging: false
});

module.exports = { sequelize };