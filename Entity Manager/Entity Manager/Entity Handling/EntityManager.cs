using System;
using System.Collections.Generic;
using System.Text;


namespace Entity_Manager.Entity_Structure.Entity_Handling
{
    public abstract class EntityManager //this will be our base structure for managing entities
    {
        protected Entity localPlayer = new Entity();
        protected List<Entity> entities = new List<Entity>();

        //method we want to define in a unique way each time

        public abstract void UpdateEntity(Entity entity); //update any entity
        public abstract void UpdateLocalPlayer(); //different method for local player only

        public abstract void UpdateEntities(); // Updates all our local players

        //methods we can use in almost all cases 

        public List<Entity> GetEntities()
        {
            return entities;
        }
        public Entity GetLocalPlayerr()
        {
            return localPlayer;
        }
    }
}
