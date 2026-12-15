using System;
using System.Collections.Generic;
using System.Text;

namespace GradWork.NetworkBackend.DTOs
{
    public class PlayerSkillDTO
    {
        public int? PlayerId { get; set; }
        public string UserName { get; set; }
        public int? SkillId { get; set; }
        public string SkillName { get; set; }
        public int? CurrentLevel { get; set; }
        public int? CurrentXP { get; set; }
        public int? XPForNextLevel { get; set; }
    }
}
