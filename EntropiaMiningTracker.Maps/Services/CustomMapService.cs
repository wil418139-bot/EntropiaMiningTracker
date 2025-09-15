using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using EntropiaMiningTracker.Core.Models;
using EntropiaMiningTracker.Core.Services;

namespace EntropiaMiningTracker.Maps.Services
{
    public class CustomMapService : IMapService
    {
        private readonly MapConfiguration _config;
        private Bitmap _mapBitmap;
        private Graphics _graphics;
        private PointF _currentPlayerPosition;
        private float _scale = 1.0f;
        private List<Claim> _claims;
        private List<DropLocation> _dropLocations;
        private MapBounds _bounds;

        public CustomMapService(MapConfiguration config)
        {
            _config = config;
            _claims = new List<Claim>();
            _dropLocations = new List<DropLocation>();
            _bounds = new MapBounds();
        }

        public Task InitializeMapAsync(string planet)
        {
            // Create a blank map or load a background map if available
            _mapBitmap = new Bitmap(2000, 2000);
            _graphics = Graphics.FromImage(_mapBitmap);
            _graphics.Clear(Color.White);
            
            return Task.CompletedTask;
        }

        public void UpdatePlayerPosition(PointF position)
        {
            _currentPlayerPosition = position;
            RedrawMap();
        }

        public void AddClaim(Claim claim)
        {
            _claims.Add(claim);
            UpdateBounds(claim.XCoordinate, claim.YCoordinate);
            RedrawMap();
        }

        public void AddDropLocation(DropLocation dropLocation)
        {
            _dropLocations.Add(dropLocation);
            UpdateBounds(dropLocation.XCoordinate, dropLocation.YCoordinate);
            RedrawMap();
        }

        public IEnumerable<Claim> GetClaimsInRadius(PointF center, float radius)
        {
            var result = new List<Claim>();
            foreach (var claim in _claims)
            {
                var distance = CalculateDistance(center, new PointF((float)claim.XCoordinate, (float)claim.YCoordinate));
                if (distance <= radius)
                {
                    result.Add(claim);
                }
            }
            return result;
        }

        public IEnumerable<DropLocation> GetDropLocationsInRadius(PointF center, float radius)
        {
            var result = new List<DropLocation>();
            foreach (var location in _dropLocations)
            {
                var distance = CalculateDistance(center, new PointF((float)location.XCoordinate, (float)location.YCoordinate));
                if (distance <= radius)
                {
                    result.Add(location);
                }
            }
            return result;
        }

        public bool IsWithinMiningRange(PointF position, DropLocation dropLocation, float miningRadius)
        {
            var distance = CalculateDistance(position, 
                new PointF((float)dropLocation.XCoordinate, (float)dropLocation.YCoordinate));
            return distance <= miningRadius;
        }

        public void GenerateHeatmap(IEnumerable<DropLocation> locations)
        {
            // Implement heatmap generation logic
            using (var heatmapBrush = new SolidBrush(Color.FromArgb(128, 255, 0, 0)))
            {
                foreach (var location in locations)
                {
                    var point = WorldToScreen(new PointF((float)location.XCoordinate, (float)location.YCoordinate));
                    _graphics.FillEllipse(heatmapBrush, point.X - 10, point.Y - 10, 20, 20);
                }
            }
        }

        public void DrawHexGrid(float hexSize)
        {
            using (var pen = new Pen(_config.GridColor))
            {
                // Simple implementation - draw rectangular grid for now
                for (float x = _bounds.MinX; x <= _bounds.MaxX; x += hexSize)
                {
                    for (float y = _bounds.MinY; y <= _bounds.MaxY; y += hexSize)
                    {
                        var center = WorldToScreen(new PointF(x, y));
                        DrawHexagon(center, hexSize * _scale, pen);
                    }
                }
            }
        }

        public byte[] ExportMapImage()
        {
            using (var ms = new System.IO.MemoryStream())
            {
                _mapBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void RedrawMap()
        {
            _graphics.Clear(Color.White);
            
            // Draw grid if enabled
            if (_config.GridOpacity > 0)
            {
                DrawHexGrid(50); // Default grid size
            }

            // Draw drop locations
            using (var brush = new SolidBrush(_config.DropLocationColor))
            {
                foreach (var location in _dropLocations)
                {
                    var point = WorldToScreen(new PointF((float)location.XCoordinate, (float)location.YCoordinate));
                    _graphics.FillEllipse(brush, point.X - 5, point.Y - 5, 10, 10);
                }
            }

            // Draw claims
            using (var brush = new SolidBrush(_config.ClaimMarkerColor))
            {
                foreach (var claim in _claims)
                {
                    var point = WorldToScreen(new PointF((float)claim.XCoordinate, (float)claim.YCoordinate));
                    _graphics.FillRectangle(brush, point.X - 5, point.Y - 5, 10, 10);
                }
            }

            // Draw player position
            using (var brush = new SolidBrush(_config.PlayerMarkerColor))
            {
                var point = WorldToScreen(_currentPlayerPosition);
                _graphics.FillEllipse(brush, point.X - 7, point.Y - 7, 14, 14);
            }
        }

        private void UpdateBounds(decimal x, decimal y)
        {
            _bounds.MinX = Math.Min(_bounds.MinX, (float)x);
            _bounds.MaxX = Math.Max(_bounds.MaxX, (float)x);
            _bounds.MinY = Math.Min(_bounds.MinY, (float)y);
            _bounds.MaxY = Math.Max(_bounds.MaxY, (float)y);
        }

        private PointF WorldToScreen(PointF worldPoint)
        {
            // Transform world coordinates to screen coordinates
            var screenX = (worldPoint.X - _bounds.MinX) * _scale;
            var screenY = (_bounds.MaxY - worldPoint.Y) * _scale;
            return new PointF(screenX, screenY);
        }

        private float CalculateDistance(PointF p1, PointF p2)
        {
            var dx = p2.X - p1.X;
            var dy = p2.Y - p1.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private void DrawHexagon(PointF center, float size, Pen pen)
        {
            var points = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                var angle = i * Math.PI / 3;
                points[i] = new PointF(
                    center.X + size * (float)Math.Cos(angle),
                    center.Y + size * (float)Math.Sin(angle)
                );
            }
            _graphics.DrawPolygon(pen, points);
        }
    }
}