using ASP.NETCORE_API.DTOs;
using ASP.NETCORE_API.Middleware;
using ASP.NETCORE_API.Models;
using ASP.NETCORE_API.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ASP.NETCORE_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController : ControllerBase
    {
        private readonly PlayersRepository _playersRepository;
        private readonly SkillsRepository _skillsRepository;
        private readonly PlayerSkillsRepository _playerSkillsRepository;
        private readonly PlayerSkillHistoriesRepository _playerSkillHistoriesRepository;

        public PlayersController(PlayersRepository playersRepository, SkillsRepository skillsRepository, PlayerSkillsRepository playerSkillsRepository, PlayerSkillHistoriesRepository playerSkillHistoriesRepository)
        {
            _playersRepository = playersRepository;
            _skillsRepository = skillsRepository;
            _playerSkillsRepository = playerSkillsRepository;
            _playerSkillHistoriesRepository = playerSkillHistoriesRepository;
        }

        [HttpGet("{playerId}/skills")]
        public async Task<ActionResult<PlayerStatsDTO>> GetPlayerSkillsAsync(int playerId)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Player? player = await HttpContext.MeasureDbAsync("db_player", () => _playersRepository.GetPlayerByIdAsync(playerId));

            //try
            //{
            //    player = await _playersRepository.GetPlayerByIdAsync(playerId);
            //}
            //finally
            //{
            //    stopwatch.Stop();

            //    HttpContext.Items[RequestTimingMiddleware.DbDurationKey] = stopwatch.Elapsed.TotalMilliseconds;
            //}

            if (player == null)
                return NotFound();

            if (player.PlayerSkills == null || player.PlayerSkills.Count == 0)
                return NotFound("This player has no skills");

            List<PlayerSkillDTO> playerSkills = new(player.PlayerSkills.Count);
            foreach (PlayerSkill skill in player.PlayerSkills)
            {
                PlayerSkillDTO dto = new()
                {
                    PlayerId = skill.PlayerId,
                    UserName = player.UserName,
                    SkillId = skill.SkillId,
                    SkillName = skill.Skill?.SkillName,
                    CurrentLevel = skill.CurrentLevel,
                    CurrentXP = skill.CurrentXP,
                    XPForNextLevel = skill.XPForNextLevel,
                };

                playerSkills.Add(dto);
            }

            PlayerStatsDTO requestedDto = new()
            {
                PlayerId = player.PlayerId,
                UserName = player.UserName,
                PlayerSkills = playerSkills
            };

            return requestedDto;
        }

        [HttpGet("{playerId}/skills/{skillId}")]
        public async Task<ActionResult<PlayerSkillDTO>> GetPlayerSkillAsync(int playerId, int skillId)
        {
            Player? player = await HttpContext.MeasureDbAsync("db_player", () => _playersRepository.GetPlayerByIdAsync(playerId));

            if (player == null)
                return NotFound();

            PlayerSkill? playerSkill = await HttpContext.MeasureDbAsync("db_playerSkill", () => _playerSkillsRepository.GetPlayerSkillAsync(playerId, skillId));
            if (playerSkill == null)
                return NotFound("Player does not have the associated skill");

            PlayerSkillDTO requestedDTO = new()
            {
                PlayerId = playerSkill.PlayerId,
                UserName = player.UserName,
                SkillId = playerSkill.SkillId,
                SkillName = playerSkill.Skill?.SkillName,
                CurrentLevel = playerSkill.CurrentLevel,
                CurrentXP = playerSkill.CurrentXP,
                XPForNextLevel = playerSkill.XPForNextLevel
            };

            return requestedDTO;
        }

        [HttpPost("{playerId}/skills/{skillId}")]
        public async Task<ActionResult<PlayerSkillDTO>> UpdatePlayerSkill(int playerId, int skillId, [FromBody] int xpGained)
        {
            Player? player = await HttpContext.MeasureDbAsync("db_player", () => _playersRepository.GetPlayerByIdAsync(playerId));

            if (player == null)
                return NotFound();

            PlayerSkill? playerSkill = await HttpContext.MeasureDbAsync("db_playerSkill", () => _playerSkillsRepository.GetPlayerSkillAsync(playerId, skillId));
            Skill? skill = await HttpContext.MeasureDbAsync("db_skill", () => _skillsRepository.GetSkillAsync(skillId));
            if (skill == null)
                return NotFound("This skill does not exist");

            if (playerSkill == null)
            {
                 playerSkill = new PlayerSkill()
                {
                    PlayerId = playerId,
                    SkillId = skillId,
                    CurrentLevel = 1,
                    CurrentXP = xpGained,
                    XPForNextLevel = skill.XPPerLevel
                };

                await HttpContext.MeasureDbAsync("db_playerSkillCreate", () => _playerSkillsRepository.CreatePlayerSkillAsync(playerSkill));
            }
            else
            {
                playerSkill.CurrentXP += (int)xpGained;
                if (playerSkill.CurrentXP >= playerSkill.XPForNextLevel)
                {
                    playerSkill.CurrentLevel++;
                    playerSkill.XPForNextLevel += skill.XPPerLevel;
                }

                await HttpContext.MeasureDbAsync("db_playerSkillUpdate", () => _playerSkillsRepository.UpdatePlayerSkillAsync(playerSkill));
            }

            PlayerSkillHistory history = new()
            {
                PlayerSkillId = playerSkill.PlayerSkillId,
                GainedXP = xpGained,
                OccurredAt = DateTime.UtcNow
            };

            await HttpContext.MeasureDbAsync("db_playerSkillHistory", () => _playerSkillHistoriesRepository.CreatePlayerSkillHistoryAsync(history));

            PlayerSkillDTO updatedSkillDTO = new()
            {
                PlayerId = playerSkill.PlayerId,
                UserName = player.UserName,
                SkillId = playerSkill.SkillId,
                SkillName = playerSkill.Skill?.SkillName,
                CurrentLevel = playerSkill.CurrentLevel,
                CurrentXP = playerSkill.CurrentXP,
                XPForNextLevel = playerSkill.XPForNextLevel
            };

            return updatedSkillDTO;
        }
    }
}
