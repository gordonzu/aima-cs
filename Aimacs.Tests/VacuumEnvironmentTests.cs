namespace Aimacs.Tests;

using static Vacuum;

public class VacEnvTests
{
    private VacEnv env1, env2, env3, env4;

    public VacEnvTests()
    {
        env1 = new VacEnv(LState.Dirty, LState.Dirty);
        env2 = new VacEnv(LState.Dirty, LState.Clean);
        env3 = new VacEnv(LState.Clean, LState.Dirty);
        env4 = new VacEnv(LState.Clean, LState.Clean);
    }

    [Fact]
    public void TestMakeVacEnv()
    {
        Assert.Equal(LState.Dirty, GetLocationState(env1, "Loc1"));    
        Assert.Equal(LState.Dirty, GetLocationState(env1, "Loc2"));    
        Assert.Equal(LState.Dirty, GetLocationState(env2, "Loc1"));    
        Assert.Equal(LState.Clean, GetLocationState(env2, "Loc2"));    
        Assert.Equal(LState.Clean, GetLocationState(env3, "Loc1"));    
        Assert.Equal(LState.Dirty, GetLocationState(env3, "Loc2"));    
        Assert.Equal(LState.Clean, GetLocationState(env4, "Loc1"));    
        Assert.Equal(LState.Clean, GetLocationState(env4, "Loc2"));    
        Assert.NotNull(env1);
    }

    [Fact]
    public void TestAddAgent() 
    {
        var a = AddMBRVAgent(env1, Location.Loc1);

        Assert.NotNull(a);
        Assert.Single(env1.Agents); 
        Assert.Equal(Location.Loc1, GetAgentLocation(a));
    }
}

public static class Vacuum
{
    public static LState GetLocationState(VacEnv env, string fieldName) 
    { 
        ArgumentNullException.ThrowIfNull(env);

        return fieldName switch
        {
            nameof(VacEnv.Loc1) => env.Loc1,
            nameof(VacEnv.Loc2) => env.Loc2,
            _ => throw new ArgumentException("Uknown location.", nameof(fieldName))
        };
    } 

    public static MBRVAgent AddMBRVAgent(VacEnv v, Location l)
    {
        return MBRVAgent.AddMBRVAgent(v, l);
    }

    public static Location GetAgentLocation(MBRVAgent a)
    {
        return a.Location;
    }

    ///////////////////////////////////////////////////////////////////////////

    public enum Location { Loc1, Loc2 }
    public enum LState : byte { Clean = 0, Dirty = 1, }

    public class VacEnv(LState s1, LState s2)
    {
        public Location l1, l2;
        public readonly LState Loc1 = s1;
        public readonly LState Loc2 = s2;

        public List<MBRVAgent> Agents
        {
            get => _agents;
            set => _agents = value ?? throw new ArgumentNullException(nameof(value));
        }

        private List<MBRVAgent> _agents = new();
    }

    public class MBRVAgent
    {
        public Location Location { get; }
        public LState State { get; }

        private MBRVAgent(Location location, LState state) 
        {
            Location = location;
            State = state;
        }

        internal static MBRVAgent AddMBRVAgent(VacEnv env, Location location)
        {
            ArgumentNullException.ThrowIfNull(env);

            var state = location switch
            {
                Location.Loc1 => env.Loc1,
                Location.Loc2 => env.Loc2,
                _ => throw new ArgumentOutOfRangeException(nameof(location))
            };

            var agent = new MBRVAgent(location, state);
            env.Agents.Add(agent);
            return agent;
        }
    }

}




