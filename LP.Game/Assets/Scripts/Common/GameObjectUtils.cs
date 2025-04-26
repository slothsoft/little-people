using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LP.Game.Common {
    public static class GameObjectUtils {
        public static bool TryGetComponent<TComponent>(this GameObject gameObject, out TComponent typedComponent) {
            if (gameObject.TryGetComponent(typeof(TComponent), out var rawConstruction) &&
                rawConstruction is TComponent tComponent) {
                typedComponent = tComponent;
                return true;
            }
            typedComponent = default;
            return false;
        }

        public static void SetPhysicsShape(this PolygonCollider2D polygonCollider, Sprite collisionSprite, int tileWidth) {
            polygonCollider.pathCount = collisionSprite.GetPhysicsShapeCount();

            var points = new List<Vector2>();
            var simplifiedPoints = new List<Vector2>();

            for (var i = 0; i < polygonCollider.pathCount; i++) {
                collisionSprite.GetPhysicsShape(i, points);
                points.NormalizePoints(tileWidth, simplifiedPoints);
                polygonCollider.SetPath(i, simplifiedPoints);
            }
        }
        
        private static void NormalizePoints(this List<Vector2> points, int tileWidth, IList<Vector2> simplifiedPoints) {
            LineUtility.Simplify(points, 0.2f, points);

            // it seems the polygon is about 2 pixels to big, so correct that for now
            var centerX = points.Select(p => p.x).Average();
            var centerY = points.Select(p => p.y).Average();
            var twoPixels = 2.0f / tileWidth;
            foreach (var point in points) {
                // if smaller than center, move to right, if bigger move to left
                var changeX = point.x < centerX ? twoPixels : -twoPixels;
                // if smaller than center, move down, if bigger move up
                var changeY = point.y < centerY ? twoPixels : -twoPixels;

                simplifiedPoints.Add(point + new Vector2(changeX, changeY));
            }
        }
    }
}