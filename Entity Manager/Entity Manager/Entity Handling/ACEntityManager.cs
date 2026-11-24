using Entity_Manager.Entity_Structure;
using Entity_Manager.Entity_Structure.Entity_Handling;
using Swed32;
using System;
using System.Collections.Generic;
using System.Text;
using Entity_Manager.Game_Offsets;

namespace Entity_Manager.Entity_Handling
{
    public class ACEntityManager : EntityManager
    {
        //unique vairalbe for assult cube

        private Swed swed;
        private IntPtr mainModule; 

        //constructor becasue we wabt fresh data from certain variables

        public ACEntityManager(Swed swedInstance, IntPtr mainModule)
        {
            this.swed = swedInstance;
            this.mainModule = mainModule;
        }

        public override void UpdateEntity(Entity entity)
        {
            entity.health = swed.ReadInt(entity.baseAddress, Offsets.health );
        }

        public override void UpdateLocalPlayer()
        {
            localPlayer.baseAddress = swed.ReadPointer(mainModule, Offsets.localPlayer);
            UpdateEntity(localPlayer);

        }

        public override void UpdateEntities()
        {
            entities.Clear();
            for (int i = 0; i < 10; i++) // loop through 10 entities
            {
                IntPtr entityAddress = swed.ReadPointer(mainModule, Offsets.entityList, i * 0x4); // 0x4 between each entity

                if (entityAddress == IntPtr.Zero)
                    continue;
                Entity entity = new Entity();
                entity.baseAddress = entityAddress;

                UpdateEntity(entity);
                entities.Add(entity);
            }
               

              

            
        }

    }
}
