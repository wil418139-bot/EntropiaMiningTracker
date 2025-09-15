using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EntropiaMiningTracker.Database.Entities
{
    public class DropLocationEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public float PositionZ { get; set; }
        public string? Description { get; set; }
        public DateTime DetectedAt { get; set; }
        public int MiningSessionId { get; set; }

        [ForeignKey("MiningSessionId")]
        public MiningSessionEntity? MiningSession { get; set; }
    }
}