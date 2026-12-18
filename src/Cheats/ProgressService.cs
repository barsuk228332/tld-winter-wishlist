using System;
using Il2Cpp;
using Il2CppTLD.Cooking;
using Il2CppTLD.Gear;
using Il2CppTLD.SaveState;

namespace WinterWishlist.Cheats
{
    /// <summary>
    /// Разблокировка прогресса: подвиги (feats), значки за испытания (badges)
    /// и рецепты/чертежи (крафты и готовка).
    /// </summary>
    internal static class ProgressService
    {
        /// <summary>Ставит 100 % прогресса всем подвигам. Пишется в профиль, а не в сейв.</summary>
        internal static string UnlockAllFeats()
        {
            try
            {
                var manager = GameManager.GetFeatsManager();
                if (manager == null)
                    return UiLang.T("Подвиги недоступны — загрузи игру", "Feats unavailable — load a game");

                int count = manager.GetNumFeats();
                if (count == 0)
                    return UiLang.T("Подвиги не загружены — открой игру", "Feats not loaded — open a game");

                int done = 0;
                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        var feat = manager.GetFeatFromIndex(i);
                        if (feat == null)
                            continue;

                        if (!feat.IsUnlocked())
                            feat.SetNormalizedProgress(1f);
                        done++;
                    }
                    catch (Exception e)
                    {
                        WinterWishlistMod.Log.Warning("Подвиг #" + i + ": " + e.Message);
                    }
                }

                SaveProfile();

                return UiLang.T("Открыто подвигов: ", "Feats unlocked: ") + done;
            }
            catch (Exception e)
            {
                WinterWishlistMod.Log.Warning("UnlockAllFeats: " + e);
                return UiLang.T("Ошибка: ", "Error: ") + e.Message;
            }
        }

        /// <summary>Открывает все значки за испытания. Пишется в профиль, а не в сейв.</summary>
        internal static string UnlockAllBadges()
        {
            try
            {
                ProfileState profile = null;
                try
                {
                    profile = ProfileState.Instance;
                }
                catch (Exception e)
                {
                    WinterWishlistMod.Log.Warning("ProfileState: " + e.Message);
                }

                int done = 0;
                foreach (BadgeInfoType type in Enum.GetValues(typeof(BadgeInfoType)))
                {
                    if (type == BadgeInfoType.None)
                        continue;

                    bool ok = false;

                    if (profile != null)
                    {
                        try
                        {
                            profile.AddUnlockedBadge(type);
                            ok = true;
                        }
                        catch (Exception e)
                        {
                            WinterWishlistMod.Log.Warning("Профиль, значок " + type + ": " + e.Message);
                        }
                    }

                    // Обновляем и UI-кеш значков, если панель уже загружена.
                    try
                    {
                        BadgeUIInfo.UnlockBadge(type, true);
                        ok = true;
                    }
                    catch (Exception e)
                    {
                        WinterWishlistMod.Log.Warning("Значок " + type + ": " + e.Message);
                    }

                    if (ok)
                        done++;
                }

                SaveProfile();

                if (done == 0)
                    return UiLang.T(
                        "Значки не загружены — открой панель «Значки» в игре и повтори",
                        "Badges not loaded — open the Badges panel in game and retry");

                return UiLang.T("Открыто значков: ", "Badges unlocked: ") + done;
            }
            catch (Exception e)
            {
                WinterWishlistMod.Log.Warning("UnlockAllBadges: " + e);
                return UiLang.T("Ошибка: ", "Error: ") + e.Message;
            }
        }

        /// <summary>Открывает все чертежи (верстаки) и кулинарные рецепты текущего сохранения.</summary>
        internal static string UnlockAllRecipes()
        {
            int blueprints = 0;
            int recipes = 0;

            try
            {
                var manager = BlueprintManager.Instance;
                if (manager != null && manager.m_AllBlueprints != null)
                {
                    var list = manager.m_AllBlueprints;
                    for (int i = 0; i < list.Count; i++)
                    {
                        try
                        {
                            var blueprint = list[i];
                            if (blueprint == null)
                                continue;

                            manager.UnlockSilent(blueprint);
                            blueprints++;
                        }
                        catch (Exception e)
                        {
                            WinterWishlistMod.Log.Warning("Чертёж #" + i + ": " + e.Message);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                WinterWishlistMod.Log.Warning("BlueprintManager: " + e.Message);
            }

            try
            {
                var book = RecipeBook.Instance;
                if (book != null && book.AllRecipes != null)
                {
                    var list = book.AllRecipes;
                    for (int i = 0; i < list.Count; i++)
                    {
                        try
                        {
                            var recipe = list[i];
                            if (recipe == null)
                                continue;

                            book.UnlockRecipe(recipe);
                            recipes++;
                        }
                        catch (Exception e)
                        {
                            WinterWishlistMod.Log.Warning("Рецепт #" + i + ": " + e.Message);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                WinterWishlistMod.Log.Warning("RecipeBook: " + e.Message);
            }

            if (blueprints == 0 && recipes == 0)
                return UiLang.T("Рецепты недоступны — загрузи игру", "Recipes unavailable — load a game");

            return UiLang.T("Открыто чертежей: ", "Blueprints unlocked: ") + blueprints
                + UiLang.T(", рецептов: ", ", recipes: ") + recipes;
        }

        private static void SaveProfile()
        {
            try
            {
                SaveGameSystem.SaveProfile();
            }
            catch (Exception e)
            {
                WinterWishlistMod.Log.Warning("Сохранение профиля: " + e.Message);
            }
        }
    }
}
