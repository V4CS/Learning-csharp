// Наследник от базового класса с уникальной логикой
// Inheritor of the base class with unique logic
using System;

namespace V4CS;

class Killer : Enemy
{
	private bool _isShooting;
	private bool _isHitting;

	public void KillerEnemy(string name, int mass, int height, bool _isShooting, bool _isHitting)
	{
		this.name = name;
		this.mass = mass;
		this.height = height;
		this._isShooting = _isShooting;
		this._isHitting = _isHitting;
		PrintTestBase();
		Shot(_isShooting);
		Hit(_isHitting);
	}

	public void Shot(bool _isShooting)
	{
		this._isShooting = _isShooting;
		if(this._isShooting)
			Console.WriteLine(this.name + " стреляет!");
		else
			Console.WriteLine(this.name + " не стреляет!");
	}
	public void Hit(bool _isHitting)
	{
		this._isHitting = _isHitting;
		if(this._isHitting)
			Console.WriteLine(this.name + " бьёт!");
		else
			Console.WriteLine(this.name + " не бьёт!");
	}
	public Killer()
    {
    	Console.WriteLine("---------------");
        Console.WriteLine($"Обьект создан!");
    }

}