namespace LP.Constructions;

public class PeopleSourceResourceCost()
    : ChangingResourceCost<PeopleSource>(
        new Dictionary<int, IDictionary<string, int>>
        {
            {
                0, new Dictionary<string, int>
                {
                    { ResourceIds.IdLog, 0 }
                }
            },
            {
                1, new Dictionary<string, int>
                {
                    { ResourceIds.IdLog, 10 },
                    { ResourceIds.IdStone, 10 }
                }
            },
        });