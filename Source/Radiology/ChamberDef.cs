using System.Collections.Generic;
using Verse;

namespace Radiology;

public class ChamberDef : ThingDef
{
    public List<AffectedBodyPart> bodyParts;
    public RadiologyEffectSpawnerDef burnEffect;
    public FloatRange burnThreshold;

    public FloatRange mutateThreshold;

    private Dictionary<BodyPartDef, float> PartsMap
    {
        get
        {
            if (field != null)
            {
                return field;
            }

            field = new Dictionary<BodyPartDef, float>();
            if (bodyParts == null)
            {
                return field;
            }

            foreach (var x in bodyParts)
            {
                field[x.part] = x.part.hitPoints;
            }

            return field;
        }
    }

    public float GetPartWeight(Pawn pawn, BodyPartRecord x)
    {
        return x.def.IsSolid(x, pawn.health.hediffSet.hediffs) ? 0f : PartsMap.TryGetValue(x.def);
    }
}