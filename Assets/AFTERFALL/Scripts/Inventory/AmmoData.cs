// AmmoData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// One asset per ammunition type. It needs no extra data: a firearm names the
// asset it takes, and reloading removes that item from the inventory.

using UnityEngine;

[CreateAssetMenu(fileName = "NewAmmo", menuName = "Afterfall/Items/Ammo")]
public class AmmoData : ItemData
{
}
