using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Models;

namespace EntropiaMiningTracker.Core.Services
{
    public interface IMapService
    {
        Task InitializeMapAsync(string planet);
        void UpdatePlayerPosition(PointF position);
        void AddClaim(Claim claim);
        void AddDropLocation(DropLocation dropLocation);
        IEnumerable<Claim> GetClaimsInRadius(PointF center, float radius);
        IEnumerable<DropLocation> GetDropLocationsInRadius(PointF center, float radius);
        bool IsWithinMiningRange(PointF position, DropLocation dropLocation, float miningRadius);
        void GenerateHeatmap(IEnumerable<DropLocation> locations);
        void DrawHexGrid(float hexSize);
        byte[] ExportMapImage();
    }

    public class MapConfiguration
    {
        public float DefaultZoomLevel { get; set; } = 1.0f;
        public Color ClaimMarkerColor { get; set; } = Color.Green;
        public Color DropLocationColor { get; set; } = Color.Blue;
        public Color PlayerMarkerColor { get; set; } = Color.Red;
        public Color GridColor { get; set; } = Color.Gray;
        public float GridOpacity { get; set; } = 0.5f;
        public string MapImagesPath { get; set; }
    }

    public class MapBounds
    {
        public float MinX { get; set; }
        public float MaxX { get; set; }
        public float MinY { get; set; }
        public float MaxY { get; set; }
    }
}