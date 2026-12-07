using RimWorld;
using System.Collections.Generic;
using Verse;

namespace VAEInsanity
{
    public class VAEInsanityModSettings : ModSettings
    {
        public static bool selfHarmEnabled = false;
        public static SanityEffect twistedMeatValue = new SanityEffect(-0.01f);
        public static SanityEffect marriageCeremonyValue = new SanityEffect(0.05f);
        public static SanityEffect partyValue = new SanityEffect(0.02f);
        public static SanityEffect killingShamblerValue = new SanityEffect(0.01f);
        public static SanityEffect killingNociosphereValue = new SanityEffect(0.05f);

        public static SanityEffect meditatingValue = new SanityEffect(0.02f);
        public static SanityEffect readingTomeValue = new SanityEffect(-0.035f);

        public static SanityEffect observingVoidDrawings = new SanityEffect(-0.003f);
        public static SanityEffect pitGateCollapsing = new SanityEffect(0.05f);
        public static SanityEffect voidClosing = new SanityEffect(1f);
        public static SanityEffect recoveringFromMadness = new SanityEffect(0.1f);

        public static SanityEffect highSanityValue = new SanityEffect(0.01f);
        public static SanityEffect lowSanityValue = new SanityEffect(-0.01f);
        public static SanityEffect duplicateSanityEffect = new SanityEffect(-0.01f);
        public static SanityEffect unnaturalCorpseSanityEffect = new SanityEffect(-0.01f);
        public static SanityEffect labyrinthSanityEffect = new SanityEffect(-0.01f);
        public static SanityEffect unnaturalDarknessSanityEffect = new SanityEffect(-0.12f);

        public static Dictionary<ThingDef, SanityEffect> suppressingEntities = new();
        public static Dictionary<ThingDef, SanityEffect> killingEntities = new();
        public static Dictionary<ThingDef, SanityEffect> studyingEntities = new();

        public static Dictionary<InteractionDef, SanityEffect> disturbingInitiatorEffects = new();
        public static Dictionary<InteractionDef, SanityEffect> interactionEffects = new();
        public static Dictionary<InteractionDef, SanityEffect> nonDisturbingInitiatorEffects = new();

        public static Dictionary<HediffDef, SanityEffect> hediffEffects = new();
        public static Dictionary<ThingDef, SanityEffect> usedThingsEffects = new();
        public static Dictionary<RitualOutcomeEffectDef, SanityEffect> ritualEffects = new();

        public static Dictionary<PsychicRitualDef_InvocationCircle, SanityEffect> invokerEffects = new();
        public static Dictionary<PsychicRitualDef_InvocationCircle, SanityEffect> targetEffects = new();
        public static Dictionary<PsychicRitualDef_InvocationCircle, SanityEffect> chanterEffects = new();

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref selfHarmEnabled, "selfHarmEnabled");
            Scribe_Deep.Look(ref twistedMeatValue, "twistedMeatValue");
            Scribe_Deep.Look(ref marriageCeremonyValue, "marriageCeremonyValue");
            Scribe_Deep.Look(ref partyValue, "partyValue");
            Scribe_Deep.Look(ref meditatingValue, "meditatingValue");
            Scribe_Deep.Look(ref readingTomeValue, "readingTomeValue");
            Scribe_Deep.Look(ref highSanityValue, "highSanityValue");
            Scribe_Deep.Look(ref lowSanityValue, "lowSanityValue");
            Scribe_Deep.Look(ref observingVoidDrawings, "observingVoidDrawings");
            Scribe_Deep.Look(ref pitGateCollapsing, "pitGateCollapsing");
            Scribe_Deep.Look(ref voidClosing, "voidClosing");
            Scribe_Deep.Look(ref recoveringFromMadness, "recoveringFromMadness");

            Scribe_Deep.Look(ref duplicateSanityEffect, "duplicateSanityEffect");
            Scribe_Deep.Look(ref unnaturalCorpseSanityEffect, "unnaturalCorpseSanityEffect");
            Scribe_Deep.Look(ref labyrinthSanityEffect, "labyrinthSanityEffect");
            Scribe_Deep.Look(ref unnaturalDarknessSanityEffect, "unnaturalDarknessSanityEffect");

            LookEffects(ref suppressingEntities, "suppressingEntities");
            LookEffects(ref killingEntities, "killingEntities");
            LookEffects(ref studyingEntities, "studyingEntities");

            LookEffects(ref disturbingInitiatorEffects, "disturbingInitiatorEffects");
            LookEffects(ref interactionEffects, "interactionEffects");
            LookEffects(ref nonDisturbingInitiatorEffects, "nonDisturbingInitiatorEffects");

            LookEffects(ref hediffEffects, "hediffEffects");
            LookEffects(ref usedThingsEffects, "usedThingsEffects");
            LookEffects(ref ritualEffects, "ritualEffects");

            LookEffects(ref invokerEffects, "invokerEffects");
            LookEffects(ref targetEffects, "targetEffects");
            LookEffects(ref chanterEffects, "chanterEffects");

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                suppressingEntities ??= new();
                killingEntities ??= new();
                studyingEntities ??= new();

                disturbingInitiatorEffects ??= new();
                interactionEffects ??= new();
                nonDisturbingInitiatorEffects ??= new();

                hediffEffects ??= new();
                usedThingsEffects ??= new();
                ritualEffects ??= new();

                invokerEffects ??= new();
                targetEffects ??= new();
                chanterEffects ??= new();

                twistedMeatValue ??= new SanityEffect(-0.01f);
                marriageCeremonyValue ??= new SanityEffect(0.05f);
                partyValue ??= new SanityEffect(0.02f);
                killingShamblerValue ??= new SanityEffect(0.01f);
                killingNociosphereValue ??= new SanityEffect(0.05f);
                meditatingValue ??= new SanityEffect(0.02f);
                readingTomeValue ??= new SanityEffect(-0.035f);

                observingVoidDrawings ??= new SanityEffect(-0.003f);
                pitGateCollapsing ??= new SanityEffect(0.05f);
                voidClosing ??= new SanityEffect(1f);
                recoveringFromMadness ??= new SanityEffect(0.1f);

                highSanityValue ??= new SanityEffect(0.01f);
                lowSanityValue ??= new SanityEffect(-0.01f);
                duplicateSanityEffect ??= new SanityEffect(-0.01f);
                unnaturalCorpseSanityEffect ??= new SanityEffect(-0.01f);
                labyrinthSanityEffect ??= new SanityEffect(-0.01f);
                unnaturalDarknessSanityEffect ??= new SanityEffect(-0.12f);
            }
        }

        private static void LookEffects<T>(ref Dictionary<T, SanityEffect> effects, string label)
            where T : Def, new()
        {
            // Def keys were already saved as names. Read the same XML as strings so a
            // definition from an uninstalled mod can be skipped without Scribe errors.
            Dictionary<string, SanityEffect> effectsByName = null;
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                effectsByName = new Dictionary<string, SanityEffect>();
                foreach (var entry in effects)
                {
                    effectsByName[entry.Key.defName] = entry.Value;
                }
            }

            Scribe_Collections.Look(ref effectsByName, label, LookMode.Value, LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                effects = new Dictionary<T, SanityEffect>();
                if (effectsByName == null)
                {
                    return;
                }

                foreach (var entry in effectsByName)
                {
                    var defName = BackCompatibility.BackCompatibleDefName(typeof(T), entry.Key, false);
                    var def = DefDatabase<T>.GetNamedSilentFail(defName);
                    if (def != null && entry.Value != null)
                    {
                        effects[def] = entry.Value;
                    }
                }
            }
        }
    }
}
