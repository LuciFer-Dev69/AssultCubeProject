using Entity_Manager.Entity_Handling;
using Entity_Manager.Entity_Structure;
using Entity_Manager.Game_Offsets;

using Swed32;

Swed swed = new Swed("ac_client");

IntPtr moduleBase = swed.GetModuleBase(".exe");

ACEntityManager entityManager = new ACEntityManager(swed, moduleBase);

entityManager.UpdateEntities();
entityManager.UpdateLocalPlayer();

foreach (Entity entity in entityManager.GetEntities())
{
    Console.WriteLine(
        $"{entity.baseAddress:X} : health: {entity.health}"
    );
}