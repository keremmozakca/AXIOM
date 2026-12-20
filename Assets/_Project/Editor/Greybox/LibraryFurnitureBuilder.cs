// Furniture of the Great Library (part of its Geometry, see LibraryBuilder):
//   - tall shelves (3.2 m) in two bands across the hall: the lanes between them are dark hiding routes,
//     the open middle aisle (x -4.6..4.6) is the guard's sight line;
//   - reading desks between the bands (each gets a desk lamp = a light island, ZoneLightsBuilder) and
//     Professor Lenz's desk in the middle aisle;
//   - shelf alcoves under the side galleries, shelves along the gallery walls (gaps left for Lenz's notes);
//   - archive stacks in two staggered rows, so the way from the archive door to the Laboratory door zigzags;
//   - Concordat crates by the archive door.
// Desks are 0.8 m high (no cover); shelves and crates are cover. Everything is static Environment.
using UnityEngine;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class LibraryFurnitureBuilder
    {
        private const string ShelfSurface = "Wood";

        public static void Build(Transform geo)
        {
            BuildHall(geo);
            BuildGalleryShelves(geo);
            BuildArchive(geo);
        }

        private static void BuildHall(Transform geo)
        {
            var hallShelf = new Vector3(0.7f, 3.2f, 4f);
            foreach (float z in new[] { 67f, 77f })
            foreach (float x in new[] { -9f, -5f, 5f, 9f })
                PropKit.Dress(Box(geo, $"Shelf_Hall_{x:0}_{z:0}", new Vector3(x, 1.6f, z), hallShelf, ShelfSurface), "PROP_Bookshelf", 90f);

            var desk = new Vector3(3f, 0.8f, 1.4f);
            foreach (float z in new[] { 62f, 72f })
            foreach (float x in new[] { -7f, 7f })
                PropKit.Dress(Box(geo, $"Desk_{x:0}_{z:0}", new Vector3(x, 0.4f, z), desk, "Wood"), "PROP_ReadingDesk");
            PropKit.Dress(Box(geo, "Desk_Lenz", new Vector3(0f, 0.4f, 72f), new Vector3(2.4f, 0.8f, 1.2f), "Wood"), "PROP_ReadingDesk");

            // Under the side galleries: shelves from the outer wall, an aisle left along the columns.
            var alcoveShelf = new Vector3(2.6f, 3f, 0.6f);
            foreach (float side in new[] { -1f, 1f })
            foreach (float z in new[] { 70.5f, 74.5f, 78.5f })
                PropKit.Dress(Box(geo, $"Shelf_Alcove_{(side < 0 ? "W" : "E")}_{z:0}", new Vector3(14.7f * side, 1.5f, z), alcoveShelf, ShelfSurface), "PROP_Bookshelf");

            Box(geo, "Crate_Archive_0", new Vector3(-14.5f, 0.6f, 83.2f), new Vector3(1.2f, 1.2f, 1.2f), "Planks");
            Box(geo, "Crate_Archive_1", new Vector3(-14.4f, 1.8f, 83.3f), new Vector3(1.2f, 1.2f, 1.2f), "Planks");
            Box(geo, "Crate_Archive_2", new Vector3(-6.4f, 0.6f, 83.6f), new Vector3(1.2f, 1.2f, 1.2f), "Planks");
        }

        // Against the outer walls of the galleries; the gaps at z 74.75 (west) and x 8 (north) are for the notes.
        private static void BuildGalleryShelves(Transform geo)
        {
            float y = LibraryBuilder.GalleryHeight + 1.4f;
            var alongZ = new Vector3(0.6f, 2.8f, 3.6f);
            foreach (float z in new[] { 70.75f, 78.75f })
            {
                PropKit.Dress(Box(geo, $"Shelf_Gallery_W_{z:0}", new Vector3(-15.7f, y, z), alongZ, ShelfSurface), "PROP_Bookshelf", 90f);
                PropKit.Dress(Box(geo, $"Shelf_Gallery_E_{z:0}", new Vector3(15.7f, y, z), alongZ, ShelfSurface), "PROP_Bookshelf", 90f);
            }
            PropKit.Dress(Box(geo, "Shelf_Gallery_E_75", new Vector3(15.7f, y, 74.75f), alongZ, ShelfSurface), "PROP_Bookshelf", 90f);
            var alongX = new Vector3(3.6f, 2.8f, 0.6f);
            foreach (float x in new[] { -6f, 0f, 3.5f })
                PropKit.Dress(Box(geo, $"Shelf_Gallery_N_{x:0}", new Vector3(x, y, 84.2f), alongX, ShelfSurface), "PROP_Bookshelf");
        }

        private static void BuildArchive(Transform geo)
        {
            var stack = new Vector3(4f, 3.2f, 0.7f);
            foreach (float x in new[] { -5f, 1f, 7f, 13f })
                PropKit.Dress(Box(geo, $"Stack_Front_{x:0}", new Vector3(x, 1.6f, 88.5f), stack, ShelfSurface), "PROP_ArchiveShelf");
            foreach (float x in new[] { -13f, -7f, -1f, 5f })
                PropKit.Dress(Box(geo, $"Stack_Back_{x:0}", new Vector3(x, 1.6f, 92.5f), stack, ShelfSurface), "PROP_ArchiveShelf");
            Box(geo, "Archive_Boxes_0", new Vector3(-14.8f, 0.4f, 95.6f), new Vector3(1.2f, 0.8f, 1.2f), "Planks");
            Box(geo, "Archive_Boxes_1", new Vector3(-13.5f, 0.4f, 95.9f), new Vector3(1f, 0.8f, 0.8f), "Planks");
            PropKit.Dress(Box(geo, "Archive_Table", new Vector3(2f, 0.4f, 95.4f), new Vector3(2.4f, 0.8f, 1.2f), "Wood"), "PROP_ReadingDesk");
        }
    }
}
