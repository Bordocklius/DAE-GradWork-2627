const {Sequelize, DataTypes} = require('sequelize');

module.exports = (sequelize) => sequelize.define(
    'Player', 
    {
        playerId: {
            type: DataTypes.INTEGER,
            primaryKey: true,
            autoIncrement: true,
            field: 'PlayerId'
        },
        username: {
            type: DataTypes.STRING(50),
            allowNull: false,
            field: 'UserName'
        },
        lastLogin: {
            type: DataTypes.DATE,
            allowNull: true,
            field: 'LastLogin'
        }
    },
    {
        tableName: 'Players',
        timestamps: false,
        schema: 'dbo'
    }
);
