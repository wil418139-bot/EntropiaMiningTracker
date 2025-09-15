using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Database.Entities;

namespace EntropiaMiningTracker.Database.Models
{
    public static class ClaimExtensions
    {
        public static ClaimEntity ToEntity(this ClaimInfo model)
        {
            return new ClaimEntity
            {
                Resource = model.Resource,
                Size = model.Size,
                PositionX = model.Location.X,
                PositionY = model.Location.Y,
                PositionZ = model.Location.Z,
                DetectedAt = model.DetectedAt,
                ImagePath = model.ImagePath,
                IsVerified = model.IsVerified
            };
        }

        public static ClaimInfo ToModel(this ClaimEntity entity)
        {
            return new ClaimInfo
            {
                Resource = entity.Resource,
                Size = entity.Size,
                Location = new Position(entity.PositionX, entity.PositionY, entity.PositionZ),
                DetectedAt = entity.DetectedAt,
                ImagePath = entity.ImagePath,
                IsVerified = entity.IsVerified
            };
        }
    }
}