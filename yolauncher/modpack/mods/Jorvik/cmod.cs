/**
* <author>Warped ibun</author>
* <email>lifxmod@gmail.com</email>
* <url>lifxmod.com</url>
* <credits>Christophe Roblin <christophe@roblin.no> modification to make it yolauncher server modpack and lifxcompatible</credits>
  <credits>Jorvik for creating the original modification</credits>
* <description>Jorvik mod introduced to be lifx and yolauncher compatible</description>
* <license>GNU GENERAL PUBLIC LICENSE Version 3, 29 June 2007</license>
*/

if (!isObject(LiFxJorvikConversion))
{
    new ScriptObject(LiFxJorvikConversion)
    {
    };
}
package LiFxJorvikConversion
{
  function LiFxJorvikConversion::setup() {
    LiFx::registerCallback($LiFx::hooks::onDatablockLoad, RegisterCarryImages, LiFxJorvikConversion);
    LiFx::registerCallback($LiFx::hooks::onMaterialsLoad, RegisterMaterials, LiFxJorvikConversion);

  }
  // Movable object types' carried-object images, declared without ids so they stay out of
  // the client's shared 40-id range (976-1015). Generated: see carryImages.cs.
  function LiFxJorvikConversion::RegisterCarryImages()
  {
    LiFx::loadRecursivelyInFolder("yolauncher/modpack/mods/Jorvik", "carryImages.cs");
  }
  function LiFxJorvikConversion::RegisterMaterials() {
    LiFx::loadRecursivelyInFolder("yolauncher/modpack/mods/Jorvik", "Jorvikmaterials.cs");
  }
  function LiFxJorvikConversion::path() {
    return $Con::File;
  }
};
activatePackage(LiFxJorvikConversion);
LiFx::registerCallback($LiFx::hooks::mods, setup, LiFxJorvikConversion);