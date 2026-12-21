const PlayerSkillSchema = {
    type: 'object',
    additionalProperties: false,
    required: [
        'skillId',
        'skillName',
        'currentLevel',
        'currentXP',
        'xpForNextLevel'
    ],
    properties: {
        playerId: { type: 'integer' },
        userName: { type: 'string' },
        skillId: { type: 'integer' },
        skillName: { type: 'string' },
        currentLevel: { type: 'integer' },
        currentXP: { type: 'integer' },
        xpForNextLevel: { type: 'integer' }
    }
};

const PlayerStatsSchema = {
    type: 'object',
    additionalProperties: false,
    required: [
        'playerId',
        'userName',
        'playerSkills'
    ],
    properties: {
        playerId: { type: 'integer' },
        userName: { type: 'string' },
        playerSkills: {
            type: 'array',
            items: PlayerSkillSchema
        }
    }
};

module.exports = {
    PlayerSkillSchema,
    PlayerStatsSchema
};