using RPGCharacterAnims;
using RPGCharacterAnims.Actions;
using RPGCharacterAnims.Lookups;
using UnityEngine;

public class RPGCharacterKeyboardInput : MonoBehaviour
{
    private RPGCharacterController rpg;

    private void Awake()
    {
        rpg = GetComponent<RPGCharacterController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && rpg.CanStartAction(HandlerTypes.Jump))
            rpg.StartAction(HandlerTypes.Jump);

        if (Input.GetKeyDown(KeyCode.LeftShift) && rpg.CanStartAction(HandlerTypes.DiveRoll))
            rpg.StartAction(HandlerTypes.DiveRoll, 1);

        if (Input.GetKeyDown(KeyCode.Q))
            rpg.StartAction(HandlerTypes.Attack, new AttackContext(HandlerTypes.Attack, Side.Left));

        if (Input.GetKeyDown(KeyCode.E))
            rpg.StartAction(HandlerTypes.Attack, new AttackContext(HandlerTypes.Attack, Side.Right));

        if (Input.GetKeyDown(KeyCode.F))
            rpg.StartAction(HandlerTypes.GetHit, new HitContext());

        if (Input.GetKeyDown(KeyCode.G) && rpg.CanStartAction(HandlerTypes.Knockdown))
            rpg.StartAction(HandlerTypes.Knockdown, new HitContext((int)KnockdownType.Knockdown1, Vector3.back));
    }
}
