/*
    i used cst's shit as a base whatever . PINEOILS DELIGHT.
 */

// revision 2: handle breaking Magick.NET changes

using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UndertaleModLib.Models;
using UndertaleModLib.Util;
using UndertaleModLib.Scripting;

EnsureDataLoaded();
string filter = "replace your shit here i cant get simpletextinput to work";
string filtertwo = "replace your mroe shit here i cant get simpletextinput to work squared";
await ExtractSprites(filter);

async Task ExtractSprites(string filter)
{
    using TextureWorker worker = new TextureWorker();
    IList<UndertaleSprite> sprites = Data.Sprites;
        sprites = new List<UndertaleSprite> { };
        foreach (UndertaleSprite sprite in Data.Sprites)
        {
  if (sprite.Name.Content.StartsWith(filter)) {
    sprite.Name.Content = sprite.Name.Content.Replace(filter, filtertwo);
    }
        }
}
