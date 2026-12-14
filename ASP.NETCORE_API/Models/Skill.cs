using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NETCORE_API.Models
{
    public class Skill
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SkillId { get; set; }

        [MaxLength(50)]
        public required string SkillName { get; set; }

        // Data properties
        public required int MaxLevel { get; set; }
        public required int XPPerLevel { get; set; }
    }
}
