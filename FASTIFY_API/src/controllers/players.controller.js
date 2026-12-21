const { getPlayerWithSkills } =
    require('../repositories/players.repository');

async function getPlayerSkills(request, reply) {
    const playerId = request.params.player_id;
    
    let player;
    let start = process.hrtime.bigint();
    try {
        player = await getPlayerWithSkills(playerId);
    }
    finally {
        let end = process.hrtime.bigint();
        let durationMs = Number(end - start) / 1_000_000;
        request.dbTimings.push({
                name: 'db_player',
                durationMs
        });
    }

    if (!player) {
        return reply.status(404).send({
            error: 'Player not found'
        });
    }

    if (!player.playerSkills || player.playerSkills.length === 0) {
            return reply
                .code(404)
                .type('text/plain; charset=utf-8')
                .send('This player has no skills');
    }

    return reply.send(toPlayerStatsDTO(player));
}

function toPlayerStatsDTO(player) {
  return {
    playerId: player.playerId,
    userName: player.username,
    playerSkills: player.playerSkills.map(playerSkill => ({
      playerId: playerSkill.playerId,
      userName: player.username,
      skillId: playerSkill.skillId,
      skillName: playerSkill.skill?.skillName ?? null,
      currentLevel: playerSkill.currentLevel,
      currentXP: playerSkill.currentXp,
      xpForNextLevel: playerSkill.xpForNextLevel
    }))
  };
}

module.exports = { getPlayerSkills };