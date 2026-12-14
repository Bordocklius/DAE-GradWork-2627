namespace ASP.NETCORE_API.DTOs
{
    public class PlayerSkillDTO
    {
        public int? PlayerId { get; set; }
        public string? UserName { get; set; }
        public int? SkillId { get; set; }
        public string? SkillName { get; set; }
        public int? CurrentLevel { get; set; }
        public int? CurrentXP { get; set; }
        public int? XPForNextLevel { get; set; }
    }
}
