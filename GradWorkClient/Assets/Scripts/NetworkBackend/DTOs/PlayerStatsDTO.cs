using GradWork.NetworkBackend.DTOs;
using System.Collections.Generic;

namespace Assets.Scripts.NetworkBackend.DTOs
{
    public class PlayerStatsDTO
    {
        public int? PlayerId { get; set; }
        public string UserName { get; set; }
        public List<PlayerSkillDTO> PlayerSkills { get; set; }
    }
}
