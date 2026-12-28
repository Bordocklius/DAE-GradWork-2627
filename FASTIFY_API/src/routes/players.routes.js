const playerController = require('../controllers/players.controller');
const {
    PlayerSkillSchema,
    PlayerStatsSchema
} = require('../schemas/player.schema');


async function routes(fastify, opts) {
    fastify.get(
        '/:player_id/skills',
        {
            schema: {
                response: {
                    200: PlayerStatsSchema
                }
            }
        },
        playerController.getPlayerSkills
    );

    fastify.get(
        '/:player_id/skills/:skill_id',
        {
            schema: {
                response: {
                    200: PlayerSkillSchema
                }
            }
        },
        playerController.getPlayerSkill
    );

    fastify.post(
        '/:player_id/skills/:skill_id',
        {
            schema: {
                body: {
                    type: 'integer',
                    minimum: 0
                },
                response: {
                    200: PlayerSkillSchema
                }
            }
        },
        playerController.updatePlayerSkill
    );
}

module.exports = routes;