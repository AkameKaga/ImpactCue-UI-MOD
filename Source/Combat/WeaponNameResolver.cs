using System;
using System.Collections.Generic;
using System.Reflection;

namespace Dizzlow.ImpactCue
{
    internal static partial class CombatIntrospection
    {
        private static MethodInfo _localizedStringMethod;
        private static bool _localizedStringMethodResolved;

        internal static string GetWeaponDisplayName(object weapon)
        {
            if (weapon == null)
                return "WEAPON";

            // Some EFT builds expose an already-resolved value. Prefer that when available.
            var directLocalized = ReadString(weapon, "LocalizedShortName");
            if (IsUsableWeaponLabel(directLocalized))
                return directLocalized.Trim();

            var raw = ReadString(weapon, "ShortName");
            var localized = TryLocalize(raw);
            if (IsUsableWeaponLabel(localized))
                return localized.Trim();

            try
            {
                var template = ReadMember(weapon, "Template");

                var templateLocalized = ReadString(template, "LocalizedShortName");
                if (IsUsableWeaponLabel(templateLocalized))
                    return templateLocalized.Trim();

                var templateRaw = ReadString(template, "ShortName");
                localized = TryLocalize(templateRaw);
                if (IsUsableWeaponLabel(localized))
                    return localized.Trim();
            }
            catch
            {
                // ignored
            }

            // A few wrappers expose an inventory Item rather than the weapon template itself.
            foreach (var memberName in new[] { "Item", "Weapon", "TemplateItem" })
            {
                try
                {
                    var inner = ReadMember(weapon, memberName);
                    if (inner == null || ReferenceEquals(inner, weapon))
                        continue;

                    var innerLocalized = ReadString(inner, "LocalizedShortName");
                    if (IsUsableWeaponLabel(innerLocalized))
                        return innerLocalized.Trim();

                    var innerRaw = ReadString(inner, "ShortName");
                    localized = TryLocalize(innerRaw);
                    if (IsUsableWeaponLabel(localized))
                        return localized.Trim();

                    var innerTemplate = ReadMember(inner, "Template");
                    var innerTemplateLocalized = ReadString(innerTemplate, "LocalizedShortName");
                    if (IsUsableWeaponLabel(innerTemplateLocalized))
                        return innerTemplateLocalized.Trim();

                    var innerTemplateRaw = ReadString(innerTemplate, "ShortName");
                    localized = TryLocalize(innerTemplateRaw);
                    if (IsUsableWeaponLabel(localized))
                        return localized.Trim();
                }
                catch
                {
                    // Try the next wrapper path.
                }
            }

            // Do not expose an unresolved localization key / numeric token in the HUD.
            return GetWeaponCategoryLabel(weapon);
        }

        private static string TryLocalize(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            key = key.Trim();

            try
            {
                var method = ResolveLocalizedStringMethod();
                if (method != null)
                {
                    var parameters = method.GetParameters();
                    var arguments = new object[parameters.Length];
                    arguments[0] = key;
                    for (var i = 1; i < parameters.Length; i++)
                        arguments[i] = parameters[i].DefaultValue;

                    var value = method.Invoke(null, arguments) as string;
                    if (IsUsableWeaponLabel(value) && !string.Equals(value.Trim(), key, StringComparison.Ordinal))
                        return value.Trim();
                }
            }
            catch
            {
                // Fall through to accepting an already-human-readable ShortName.
            }

            // Some item sources already contain a human-readable ShortName rather than a locale key.
            return IsUsableWeaponLabel(key) ? key : string.Empty;
        }

        private static MethodInfo ResolveLocalizedStringMethod()
        {
            if (_localizedStringMethodResolved)
                return _localizedStringMethod;

            _localizedStringMethodResolved = true;

            try
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();

                // Prefer EFT's own Assembly-CSharp implementation before any mod-provided extension.
                for (var pass = 0; pass < 2 && _localizedStringMethod == null; pass++)
                {
                    foreach (var assembly in assemblies)
                    {
                        var isAssemblyCSharp = string.Equals(assembly.GetName().Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase);
                        if ((pass == 0) != isAssemblyCSharp)
                            continue;

                        foreach (var type in SafeGetTypes(assembly))
                        {
                            if (type == null || !type.IsAbstract || !type.IsSealed)
                                continue;

                            MethodInfo[] methods;
                            try
                            {
                                methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                            }
                            catch
                            {
                                continue;
                            }

                            foreach (var method in methods)
                            {
                                if (!string.Equals(method.Name, "Localized", StringComparison.Ordinal) ||
                                    method.ReturnType != typeof(string) ||
                                    method.IsGenericMethodDefinition ||
                                    !method.IsDefined(typeof(System.Runtime.CompilerServices.ExtensionAttribute), false))
                                    continue;

                                var parameters = method.GetParameters();
                                if (parameters.Length == 0 || parameters[0].ParameterType != typeof(string))
                                    continue;

                                var optionalTail = true;
                                for (var i = 1; i < parameters.Length; i++)
                                {
                                    if (!parameters[i].IsOptional)
                                    {
                                        optionalTail = false;
                                        break;
                                    }
                                }

                                if (optionalTail)
                                {
                                    _localizedStringMethod = method;
                                    break;
                                }
                            }

                            if (_localizedStringMethod != null)
                                break;
                        }

                        if (_localizedStringMethod != null)
                            break;
                    }
                }
            }
            catch
            {
                _localizedStringMethod = null;
            }

            return _localizedStringMethod;
        }

        private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                var result = new List<Type>();
                if (ex.Types != null)
                {
                    foreach (var type in ex.Types)
                    {
                        if (type != null)
                            result.Add(type);
                    }
                }

                return result;
            }
            catch
            {
                return Array.Empty<Type>();
            }
        }

        private static bool IsUsableWeaponLabel(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var text = value.Trim();
            if (text.Length > 48)
                return false;

            // Reject values that are clearly unresolved localization/template IDs.
            var allDigits = true;
            foreach (var c in text)
            {
                if (!char.IsDigit(c))
                {
                    allDigits = false;
                    break;
                }
            }

            if (allDigits)
                return false;

            if (text.Length == 24)
            {
                var allHex = true;
                foreach (var c in text)
                {
                    if (!Uri.IsHexDigit(c))
                    {
                        allHex = false;
                        break;
                    }
                }

                if (allHex)
                    return false;
            }

            if (text.IndexOf(" ShortName", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("ShortName_", StringComparison.OrdinalIgnoreCase) >= 0)
                return false;

            return true;
        }

        private static string GetWeaponCategoryLabel(object weapon)
        {
            if (weapon == null)
                return "WEAPON";

            var probes = new List<string>
            {
                weapon.GetType().Name,
                ReadText(weapon, "WeapClass", "weapClass", "WeaponClass", "weaponClass", "WeaponType", "weaponType", "Class", "Type")
            };

            try
            {
                var template = ReadMember(weapon, "Template");
                if (template != null)
                {
                    probes.Add(template.GetType().Name);
                    probes.Add(ReadText(template, "WeapClass", "weapClass", "WeaponClass", "weaponClass", "WeaponType", "weaponType", "Class", "Type", "ShortName", "Name"));

                    var props = ReadMember(template, "_props") ?? ReadMember(template, "Props");
                    if (props != null)
                        probes.Add(ReadText(props, "WeapClass", "weapClass", "WeaponClass", "weaponClass", "WeaponType", "weaponType", "Class", "Type"));
                }
            }
            catch
            {
                // ignored
            }

            var text = string.Join(" ", probes).ToLowerInvariant();

            if (ContainsAny(text, "sniper", "marksman", "dmr", "bolt action", "bolt-action", "sv-98", "m700", "dvl", "axmc", "t-5000"))
                return "SR";
            if (ContainsAny(text, "shotgun", "saiga-12", "mp-133", "mp-153", "mp-155", "m870", "m590", "ks-23"))
                return "SG";
            if (ContainsAny(text, "smg", "submachine", "mp5", "mp7", "mp9", "vector", "ump", "p90", "pp-19", "ppsh", "saiga-9"))
                return "SMG";
            if (ContainsAny(text, "machinegun", "machine gun", "lmg", "rpk", "pkm", "pkp"))
                return "LMG";
            if (ContainsAny(text, "pistol", "handgun", "revolver", "glock", "p226", "m9", "usp", "pl-15", "five-seven", "fn57", "rsh"))
                return "Pistol";
            if (ContainsAny(text, "melee", "knife", "machete", "sword", "axe"))
                return "Melee";
            if (ContainsAny(text, "launcher", "grenade launcher", "rpg"))
                return "GL";
            if (ContainsAny(text, "assaultrifle", "assault rifle", "assaultcarbine", "assault carbine", "carbine", "ak-", "akm", "m4a1", "hk416", "g36", "scar", "aug", "mcx", "rd-704", "mdr"))
                return "AR";

            return "WEAPON";
        }

        private static bool ContainsAny(string text, params string[] values)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            foreach (var value in values)
            {
                if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }
    }
}
