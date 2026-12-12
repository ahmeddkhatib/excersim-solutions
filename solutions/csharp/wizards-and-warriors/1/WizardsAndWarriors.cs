abstract class Character
{
    private string _characterType;
    
    protected Character(string characterType)
    {
        _characterType = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        return false;
    }

    public override string ToString()
    {
        return "Character is a " + _characterType;
    }
}

class Warrior : Character
{
    private int _dmgPoints;
    private Character target;
    
    public Warrior() : base("Warrior")
    {
    }

    public override int DamagePoints(Character target)
    {
        if (target.Vulnerable()) {
            _dmgPoints = 10;
        } else {
            _dmgPoints = 6;
        }
        return _dmgPoints;
    }
}

class Wizard : Character
{
    private string _prepSpell = "";
    private int _dmgPoints;
    
    public Wizard() : base("Wizard")
    {
    }

    public override bool Vulnerable() 
    {
        if (_prepSpell == "") {
            return true;
        }
        return false;
    }

    public override int DamagePoints(Character target)
    {
        if (_prepSpell == "") {
            _dmgPoints = 3;
        } else {
            _dmgPoints = 12;
        }
        return _dmgPoints;
    }

    public void PrepareSpell()
    {
        _prepSpell = "Stupify";
    }
}
