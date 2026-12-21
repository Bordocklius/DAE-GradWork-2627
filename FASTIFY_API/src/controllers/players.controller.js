const { getPlayerWithSkills, getPlayerSkillRecord } =
    require('../repositories/players.repository');
const { getSkillById } = require('../repositories/skills.repository');
const { PlayerSkill, PlayerSkillHistory } = require('../models');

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

async function getPlayerSkill(request, reply) {
    const playerId = request.params.player_id;
    const skillId = request.params.skill_id;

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

    let playerSkill;
    start = process.hrtime.bigint();
    try {
        playerSkill = await getPlayerSkillRecord(playerId, skillId);
    }
    finally {
        let end = process.hrtime.bigint();
        let durationMs = Number(end - start) / 1_000_000;
        request.dbTimings.push({
                name: 'db_playerSkill',
                durationMs
        });
    }

    if (!playerSkill) {
        return reply.status(404).send({
            error: 'Player does not have associated skill'
        });
    }

    return reply.send({
        playerId: player.playerId,
        userName: player.username,
        skillId: playerSkill.skillId,
        skillName: playerSkill.skill?.skillName ?? null,
        currentLevel: playerSkill.currentLevel,
        currentXP: playerSkill.currentXp,
        xpForNextLevel: playerSkill.xpForNextLevel
    });
}

async function updatePlayerSkill(request, reply) {
    const playerId = request.params.player_id;
    const skillId = request.params.skill_id;
    const xpGained = request.body;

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

    let playerSkill;
    start = process.hrtime.bigint();
    try {
        playerSkill = await getPlayerSkillRecord(playerId, skillId);
    }
    finally {
        let end = process.hrtime.bigint();
        let durationMs = Number(end - start) / 1_000_000;
        request.dbTimings.push({
                name: 'db_playerSkill',
                durationMs
        });
    }

    let skill;
    start = process.hrtime.bigint();
    try {
        skill = await getSkillById(skillId);
    }
    finally {
        let end = process.hrtime.bigint();
        let durationMs = Number(end - start) / 1_000_000;
        request.dbTimings.push({
                name: 'db_skill',
                durationMs
        });
    }

    if(!skill) {
        return reply.status(404).send({
            error: 'Skill does not exist'
        });
    }

    if(!playerSkill) {
        playerSkill = PlayerSkill.build({
            playerId: player.playerId,
            skillId: skill.skillId,
            currentLevel: 1,
            currentXp: xpGained,
            xpForNextLevel: skill.xpPerLevel
        });

        start = process.hrtime.bigint();
        try {
            await playerSkill.save();
        }
        finally {
            let end = process.hrtime.bigint();
            let durationMs = Number(end - start) / 1_000_000;
            request.dbTimings.push({
                name: 'db_playerSkillCreate',
                durationMs
            });
        }
    }
    else {
        playerSkill.currentXp += xpGained;
        if(playerSkill.currentXp >= playerSkill.xpForNextLevel) {
            playerSkill.currentLevel += 1;
            playerSkill.xpForNextLevel += skill.xpPerLevel;
        }

        start = process.hrtime.bigint();
        try {
            await playerSkill.save();
        }
        finally {
            let end = process.hrtime.bigint();
            let durationMs = Number(end - start) / 1_000_000;
            request.dbTimings.push({
                name: 'db_playerSkillUpdate',
                durationMs
            });
        }
    }

    let history = PlayerSkillHistory.build({
        playerSkillId: playerSkill.playerSkillId,
        gainedXp: xpGained,
        occuredAt: new Date()
    });

    start = process.hrtime.bigint();
    try {
        await history.save();
    }
    finally {
        let end = process.hrtime.bigint();
        let durationMs = Number(end - start) / 1_000_000;
        request.dbTimings.push({
            name: 'db_playerSkillHistory',
            durationMs
        });
    }

    return reply.send({
        playerId: player.playerId,
        userName: player.username,
        skillId: playerSkill.skillId,
        skillName: playerSkill.skill?.skillName ?? null,
        currentLevel: playerSkill.currentLevel,
        currentXP: playerSkill.currentXp,
        xpForNextLevel: playerSkill.xpForNextLevel
    })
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

module.exports = { getPlayerSkills, getPlayerSkill, updatePlayerSkill };