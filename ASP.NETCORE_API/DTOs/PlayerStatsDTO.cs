namespace ASP.NETCORE_API.DTOs
{
    public class PlayerStatsDTO
    {
        public int? PlayerId { get; set; }
        public string? UserName { get; set; }
        public List<PlayerSkillDTO>? PlayerSkills { get; set; }
    }
}
