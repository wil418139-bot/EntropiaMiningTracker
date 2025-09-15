using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntropiaMiningTracker.Database.Entities
{
    public class ClaimEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string Resource { get; set; }
        
        [Required]
        public float Size { get; set; }
        
        [Required]
        public float PositionX { get; set; }
        
        [Required]
        public float PositionY { get; set; }
        
        [Required]
        public float PositionZ { get; set; }
        
        [Required]
        public DateTime DetectedAt { get; set; }
        
        [Required]
        [MaxLength(500)]
        public required string ImagePath { get; set; }
        
        public bool IsVerified { get; set; }
        
        [ForeignKey("MiningSession")]
        public int? MiningSessionId { get; set; }
        
        public MiningSessionEntity? MiningSession { get; set; }
    }
}