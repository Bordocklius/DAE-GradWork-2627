const {
    Player,
    PlayerSkill,
    Skill
} = require('../models');


async function getPlayerWithSkills(playerId) {

    return await Player.findByPk(playerId, {
        include: [
            {
                model: PlayerSkill,
                as: 'playerSkills',
                required: false,
                include: [
                    {
                        model: Skill,
                        as: 'skill',
                        required: false
                    }
                ]
            }
        ],
        order: [
            [
                { model: PlayerSkill, as: 'playerSkills' },
                'skillId',
                'ASC'
            ]
        ]
    });
}

async function getPlayerSkillRecord(playerId, skillId) {
    return await PlayerSkill.findOne({
        include: [
            { 
                model: Skill, 
                as: 'skill', 
                required: false 
            }
        ],
        where: {
            playerId,
            skillId
        }
    });
}

module.exports = {
    getPlayerWithSkills,
    getPlayerSkillRecord
};