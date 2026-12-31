// Создание и настройка объектов
// Creating and configuring objects
namespace V4CS;

class EnemyManager
{
    static void Main()
    {
        Killer Bobik = new Killer();
        bool isShootingBobik = Bobik.YesNo("Будет ли Бобик стрелять?: ");
        bool isHittingBobik = Bobik.YesNo("Будет ли Бобик бить?: ");
        Bobik.KillerEnemy("Бобик", 300, 10, isShootingBobik, isHittingBobik);

        Killer Vasa = new Killer();
        bool isShootingVasa = Vasa.YesNo("Будет ли Вася стрелять?: ");
        bool isHittingVasa = Vasa.YesNo("Будет ли Вася бить?: ");
        Vasa.KillerEnemy("Вася", 8, 15, isShootingVasa, isHittingVasa);
    }
}