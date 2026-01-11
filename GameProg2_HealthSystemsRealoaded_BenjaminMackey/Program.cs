using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameProg2_HealthSystemsRealoaded_BenjaminMackey
{

    //health class-------------------------------
    public class Health
    {
        public int health { get; private set; }
        public int maxHealth { get; private set; }

        public Health(int maxHealth)
        {
            this.health = maxHealth;
            this.maxHealth = maxHealth;
        }

        public void TakeDamage(int damage)
        {
            this.health -= damage.Clamp(0, this.health);
            if (damage < 0) Console.WriteLine("No negative numbers! (Use Health.Heal() instead)");
        }

        public void Heal(int healAmnt)
        {
            this.health += healAmnt.Clamp(0, this.maxHealth - this.health);
            if (healAmnt < 0) Console.WriteLine("No negative numbers! (Use Health.TakeDamage instead)");
        }

    }
    //---------------------------------------------

    //player class---------------------------------

    public class Player
    {
        public string name { get; private set; }

        public Health health { get; private set; }
        public Health shield { get; private set; }

        public Player(string name, int maxHealth, int maxShield)
        {
            this.health = new Health(maxHealth);
            this.shield = new Health(maxShield);
            this.name = name;
        }


        public void TakeDamage(int damage)
        {
            health.TakeDamage(damage.Clamp(shield.health + 1, int.MaxValue) - (shield.health + 1));
            shield.TakeDamage(damage);
        }

        public void Heal(int health)
        {
            this.health.Heal(health);  
        }

        private string[] healthStatusTexts = {"Dead", "Brink of death", "Feelin it, Mr.Crabs", "Hard times", "And I still dont know how I even survived", "pretty good", "Perfect"};
        public string GetStatusString()
        {
            string toReturn = "Shield Status: ";

            if (shield.health <= 0) toReturn += "Cracked";
            else toReturn += "Intact";

            for (int i = 0; i < healthStatusTexts.Length; i++)
            {
                if (health.health  <= ((float)i) * ((float)health.maxHealth / ((float)healthStatusTexts.Length - 1)))
                {
                    toReturn += ("\nHealth status: " + healthStatusTexts[i]);
                    break;
                }
            }

            return toReturn;
        }
    }
    //---------------------------------------------------
    internal class Program
    {
        static Random rand = new Random();
        static void Main(string[] args)
        {
            Console.Write("Please enter a name for your player: ");
            Player player = new Player(Console.ReadLine(), 100, 100);

            while (player.health.health > 0)
            {
                ConsoleKey key;
                while(true)
                {
                    Console.Write("Press D to take damage, or H to heal...");
                    key =  Console.ReadKey(true).Key;
                    Console.Clear();
                    if (key == ConsoleKey.H || key == ConsoleKey.D) break;
                }
               
                int modNum = rand.Next(1,21);
                if (key == ConsoleKey.D) player.TakeDamage(modNum);
                else if (key == ConsoleKey.H) player.Heal(modNum);

                Console.Write("\n" + player.GetStatusString());
                Console.ReadKey(true);
                Console.Clear();
            }
            Console.Write("\n You died!");
        }
    }
}
