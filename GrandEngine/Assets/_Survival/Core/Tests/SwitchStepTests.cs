using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SWITCH-READ-1 (31 Dec): the switch file's statics are set at AfterAssembliesLoaded (SheetRows.EarlyStatics), after every class clears its own
    // at SubsystemRegistration; a restart (CrashWatchRestart) replays that whole step after its clears. So the step must stay SheetRows' alone:
    // anything else put there would run again at each death, and anything that clears a switch there would undo the file.
    public class SwitchStepTests
    {
        [Test] public void OnlySheetRowsRunsAfterTheAssembliesLoad()
        {
            var used = new List<string>(); const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("GE.", StringComparison.Ordinal)))
            {
                Type[] types; try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types; }
                foreach (var t in types) if (t != null) foreach (var m in t.GetMethods(all))
                {
                    var a = m.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
                    if (a != null && a.loadType == RuntimeInitializeLoadType.AfterAssembliesLoaded) used.Add($"{t.FullName}.{m.Name}");
                }
            }
            Assert.That(used, Is.EquivalentTo(new[] { "GE.Survival.Core.SheetRows.EarlyStatics" }), "the switch file's step: " + string.Join(", ", used));
        }
    }
}
