namespace Aimacs.Tests;

using static Vacuum;

public class VacuumEnvironmentTests
{
    private VacuumEnvironment env1, env2, env3, env4;
    private ModelBasedReflexVacuumAgent agent;

    public VacuumEnvironmentTests()
    {
        env1 = new VacuumEnvironment(LocationState.Dirty, LocationState.Dirty);
        env2 = new VacuumEnvironment(LocationState.Dirty, LocationState.Clean);
        env3 = new VacuumEnvironment(LocationState.Clean, LocationState.Dirty);
        env4 = new VacuumEnvironment(LocationState.Clean, LocationState.Clean);
        agent = new ModelBasedReflexVacuumAgent();
    }

    [Fact]
    public void TestMakeVacuumEnvironment()
    {
        Assert.Equal(LocationState.Dirty, GetLocationState(env1, "Location1"));    
        Assert.Equal(LocationState.Dirty, GetLocationState(env1, "Location2"));    
        Assert.Equal(LocationState.Dirty, GetLocationState(env2, "Location1"));    
        Assert.Equal(LocationState.Clean, GetLocationState(env2, "Location2"));    
        Assert.Equal(LocationState.Clean, GetLocationState(env3, "Location1"));    
        Assert.Equal(LocationState.Dirty, GetLocationState(env3, "Location2"));    
        Assert.Equal(LocationState.Clean, GetLocationState(env4, "Location1"));    
        Assert.Equal(LocationState.Clean, GetLocationState(env4, "Location2"));    
        Assert.NotNull(env1);
    }
}

public static class Vacuum
{
    public static LocationState GetLocationState(VacuumEnvironment env, string fieldName) 
    { 
        ArgumentNullException.ThrowIfNull(env);

        return fieldName switch
        {
            nameof(VacuumEnvironment.Location1) => env.Location1,
            nameof(VacuumEnvironment.Location2) => env.Location2,
            _ => throw new ArgumentException("Uknown location.", nameof(fieldName))
        };
    } 

    public enum LocationState : byte { Clean = 0, Dirty = 1, }

    public class VacuumEnvironment(LocationState s1, LocationState s2)
    {
        public readonly LocationState Location1 = s1;
        public readonly LocationState Location2 = s2;
    }

    public class ModelBasedReflexVacuumAgent()
    {

    }

}




