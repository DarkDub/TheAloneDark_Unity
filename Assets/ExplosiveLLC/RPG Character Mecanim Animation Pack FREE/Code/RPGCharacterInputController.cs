using System;
using UnityEngine;
using RPGCharacterAnims.Actions;
using RPGCharacterAnims.Lookups;

namespace RPGCharacterAnims
{
    [HelpURL("https://docs.unity3d.com/Manual/class-InputManager.html")]

    public class RPGCharacterInputController : MonoBehaviour
    {
        RPGCharacterController rpgCharacterController;

        // Inputs.
        private float inputHorizontal = 0;
        private float inputVertical = 0;
        private bool inputJump;
        private bool inputLightHit;
        private bool inputKnockdown;
        private bool inputAttackL;
        private bool inputAttackR;
        private float inputSwitchUpDown;
        private float inputAimBlock;
        private bool inputAiming;
        private bool inputFace;
        private float inputFacingHorizontal;
        private float inputFacingVertical;
        private bool inputRoll;

        // Variables.
        private Vector3 moveInput;
        private bool isJumpHeld;
        private float inputPauseTimeout = 0;
        private bool inputPaused = false;

        // 🔄 Estado de arma (toggle con tecla 1).
        private bool weaponEquipped = false;

        private void Awake()
        { rpgCharacterController = GetComponent<RPGCharacterController>(); }

        private void Update()
        {
            // Pause input para otros sistemas externos.
            if (inputPaused)
            {
                if (Time.time > inputPauseTimeout) { inputPaused = false; }
                else { return; }
            }

            if (!inputPaused) { Inputs(); }

            Moving();
            Jumping();
            Damage();
            SwitchWeapons();
            Strafing();
            Facing();
            Aiming();
            Rolling();
            Attacking();
        }

        public void PauseInput(float timeout)
        {
            inputPaused = true;
            inputPauseTimeout = Time.time + timeout;
        }

        private void Inputs()
        {
            // Movimiento
            inputHorizontal = Input.GetAxisRaw("Horizontal");
            inputVertical = Input.GetAxisRaw("Vertical");

            // Saltar
            inputJump = Input.GetKeyDown(KeyCode.Space);
            isJumpHeld = Input.GetKey(KeyCode.Space);

            // Apuntar / Bloquear (clic derecho)
            inputFace = Input.GetMouseButton(1);
            inputAiming = Input.GetMouseButton(1);
            inputAimBlock = inputAiming ? -1f : 0f;

            // Facing opcional con flechas
            inputFacingHorizontal = (Input.GetKey(KeyCode.LeftArrow) ? -1f : 0f) + (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f);
            inputFacingVertical = (Input.GetKey(KeyCode.DownArrow) ? -1f : 0f) + (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f);

            // Rodar
            inputRoll = Input.GetKeyDown(KeyCode.LeftShift);

            // Ataques
            inputAttackL = Input.GetKeyDown(KeyCode.Q);
            inputAttackR = Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0);

            // Golpe ligero / prueba
            inputLightHit = Input.GetKeyDown(KeyCode.F);

            // Derribo
            inputKnockdown = Input.GetKeyDown(KeyCode.G);

            // ⚔️ Toggle arma (tecla 1)
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                weaponEquipped = !weaponEquipped; // alterna estado

                if (weaponEquipped)
                {
                    // Sacar arma → marcar cambio a TwoHandSword
                    inputSwitchUpDown = 1f;
                }
                else
                {
                    // Guardar arma → forzar cambio a Unarmed
                    inputSwitchUpDown = -1f;
                }
            }
            else
            {
                inputSwitchUpDown = 0f;
            }

            // SlowTime / Pause
            if (rpgCharacterController.HandlerExists(HandlerTypes.SlowTime))
            {
                if (Input.GetKeyDown(KeyCode.T))
                {
                    if (!rpgCharacterController.TryStartAction(HandlerTypes.SlowTime, 0.0125f))
                        rpgCharacterController.TryEndAction(HandlerTypes.SlowTime);
                }
                if (Input.GetKeyDown(KeyCode.P))
                {
                    if (!rpgCharacterController.TryStartAction(HandlerTypes.SlowTime, 0f))
                        rpgCharacterController.TryEndAction(HandlerTypes.SlowTime);
                }
            }
        }

        public bool HasMoveInput() => moveInput.magnitude > 0.1f;
        public bool HasAimInput() => inputAiming || inputAimBlock < -0.1f;
        public bool HasFacingInput() =>
            (inputFacingHorizontal < -0.05 || inputFacingHorizontal > 0.05) ||
            (inputFacingVertical < -0.05 || inputFacingVertical > 0.05) ||
            inputFace;

        public void Moving()
        {
            moveInput = new Vector3(inputHorizontal, inputVertical, 0f);
            if (HasMoveInput()) { rpgCharacterController.SetMoveInput(moveInput); }
            else { rpgCharacterController.SetMoveInput(Vector3.zero); }
        }

        private void Jumping()
        {
            if (!rpgCharacterController.HandlerExists(HandlerTypes.Jump)) { return; }

            var jumpInput = isJumpHeld ? Vector3.up : Vector3.zero;
            rpgCharacterController.SetJumpInput(jumpInput);

            if (inputJump && rpgCharacterController.CanStartAction(HandlerTypes.Jump))
            { rpgCharacterController.StartAction(HandlerTypes.Jump); }
            else if (inputJump && rpgCharacterController.CanStartAction(HandlerTypes.DoubleJump))
            { rpgCharacterController.StartAction(HandlerTypes.DoubleJump); }
        }

        public void Rolling()
        {
            if (!inputRoll ||
                !rpgCharacterController.HandlerExists(HandlerTypes.DiveRoll) ||
                !rpgCharacterController.CanStartAction(HandlerTypes.DiveRoll)) { return; }

            rpgCharacterController.StartAction(HandlerTypes.DiveRoll, 1);
        }

        private void Aiming() { Strafing(); }

        private void Strafing()
        {
            if (!rpgCharacterController.HandlerExists(HandlerTypes.Strafe) || !rpgCharacterController.canStrafe) { return; }
            if (inputAimBlock < -0.1f || inputAiming) { rpgCharacterController.TryStartAction(HandlerTypes.Strafe); }
            else { rpgCharacterController.TryEndAction(HandlerTypes.Strafe); }
        }

        private void Facing()
        {
            if (!rpgCharacterController.HandlerExists(HandlerTypes.Face)) { return; }
            if (!rpgCharacterController.canFace) { return; }

            if (HasFacingInput())
            {
                if (inputFace)
                {
                    var playerPlane = new Plane(Vector3.up, transform.position);
                    var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    var hitdist = 0.0f;
                    if (playerPlane.Raycast(ray, out hitdist))
                    {
                        var targetPoint = ray.GetPoint(hitdist);
                        var lookTarget = new Vector3(targetPoint.x - transform.position.x, transform.position.z - targetPoint.z, 0);
                        rpgCharacterController.SetFaceInput(lookTarget);
                    }
                }
                else
                {
                    rpgCharacterController.SetFaceInput(new Vector3(inputFacingHorizontal, inputFacingVertical, 0));
                }
                rpgCharacterController.TryStartAction(HandlerTypes.Face);
            }
            else { rpgCharacterController.TryEndAction(HandlerTypes.Face); }
        }

        private void Attacking()
        {
            if (!rpgCharacterController.HandlerExists(HandlerTypes.Attack)) { return; }
            if (!rpgCharacterController.CanStartAction(HandlerTypes.Attack)) { return; }

            if (inputAttackL)
                rpgCharacterController.StartAction(HandlerTypes.Attack, new AttackContext(HandlerTypes.Attack, Side.Left));
            else if (inputAttackR)
                rpgCharacterController.StartAction(HandlerTypes.Attack, new AttackContext(HandlerTypes.Attack, Side.Right));
        }

        private void Damage()
        {
            if (rpgCharacterController.HandlerExists(HandlerTypes.GetHit))
            {
                if (inputLightHit) { rpgCharacterController.StartAction(HandlerTypes.GetHit, new HitContext()); }
            }
            if (rpgCharacterController.HandlerExists(HandlerTypes.Knockdown))
            {
                if (inputKnockdown && rpgCharacterController.CanStartAction(HandlerTypes.Knockdown))
                { rpgCharacterController.StartAction(HandlerTypes.Knockdown, new HitContext((int)KnockdownType.Knockdown1, Vector3.back)); }
            }
        }

        private void SwitchWeapons()
        {
            if (!rpgCharacterController.HandlerExists(HandlerTypes.SwitchWeapon)) { return; }
            if (!rpgCharacterController.CanStartAction(HandlerTypes.SwitchWeapon)) { return; }

            var doSwitch = false;
            var context = new SwitchWeaponContext();
            var weaponNumber = Weapon.Unarmed;

            if (Mathf.Abs(inputSwitchUpDown) > 0.1f)
            {
                if (weaponEquipped)
                {
                    weaponNumber = Weapon.TwoHandSword;
                }
                else
                {
                    weaponNumber = Weapon.Unarmed;
                }

                doSwitch = true;
                context.type = HandlerTypes.Switch;
                context.side = "None";
                context.leftWeapon = Weapon.Unarmed;
                context.rightWeapon = weaponNumber;
            }

            if (doSwitch) { rpgCharacterController.StartAction(HandlerTypes.SwitchWeapon, context); }
        }
    }
}
