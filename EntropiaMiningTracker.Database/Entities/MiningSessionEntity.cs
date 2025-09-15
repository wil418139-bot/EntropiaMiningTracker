using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntropiaMiningTracker.Database.Entities
{
    public class MiningSessionEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        public DateTime? EndTime { get; set; }
        
        public virtual ICollection<ClaimEntity> Claims { get; set; } = new HashSet<ClaimEntity>();
    }
}