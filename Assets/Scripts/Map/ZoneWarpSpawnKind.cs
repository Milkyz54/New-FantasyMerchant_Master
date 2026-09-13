namespace FantasyMerchant.Map
{
    /// <summary>ชนิดวาร์ป — ใช้ resolve ตำแหน่งหลังโหลดซีนเป้าหมายแล้ว.</summary>
    public enum ZoneWarpSpawnKind
    {
        None = 0,
        LakeFromForest = 1,
        ForestFromLake = 2,
        ForestFromMain = 3,
        CityFromMain = 4,
    }
}
