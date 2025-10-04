using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Public for external hooks
    public Vector3 Velocity { get; private set; }
    public FrameInput Input { get; private set; }
    public bool JumpingThisFrame { get; private set; }
    public bool LandingThisFrame { get; private set; }
    public Vector3 RawMovement { get; private set; }
    public bool Grounded => _colDown;

    private Vector3 _lastPosition;
    public float _currentHorizontalSpeed, _currentVerticalSpeed;
    bool playMoveSound = false;
    float intervalToPlayMoveSound = 0.2f;
    float currentIntervalToPlayMoveSound = 0;
    bool playJumpSound = false;
    float intervalToPlayJumpSound = 0.2f;
    float currentIntervalToPlayJumpSound = 0;

    // This is horrible, but for some reason colliders are not fully established when update starts...
    private bool _active;
    void Awake() => Invoke(nameof(Activate), 0.5f);
    void Activate() => _active = true;

    private void Update()
    {
        if (!_active) return;
        // Calculate velocity
        Velocity = (transform.position - _lastPosition) / Time.deltaTime;
        _lastPosition = transform.position;

        if (this.isOnPipe)
        {
            LandingThisFrame = false;
            Input = new FrameInput
            {
                JumpDown = false,
                JumpUp = false,
                X = 0
            };

            Vector3 currentDestination = this.pipePath[this.pipePathIndex];
            this.gameObject.transform.position = Vector3.MoveTowards(this.gameObject.transform.position, this.pipePath[this.pipePathIndex], this.pipeSpeed * Time.deltaTime);

            float diffX = currentDestination.x - this.gameObject.transform.position.x;
            if (diffX != 0) _playerAnimator.FlipSprite(diffX);

            if (Vector3.Distance(this.gameObject.transform.position, currentDestination) < 0.01f)
            {
                this.pipePathIndex++;
                if (this.pipePathIndex == this.pipePathIndexTeleport)
                {
                    this.gameObject.transform.position = this.pipePath[this.pipePathIndex];
                    this.pipePathIndex++;
                }

                if (this.pipePathIndex >= this.pipePath.Count())
                {
                    this.isOnPipe = false;
                }
            }
        } else
        {
            GatherInput();

            RunCollisionChecks();

            CalculateWalk(); // Horizontal movement
            CalculateJumpApex(); // Affects fall speed, so calculate before gravity
            CalculateGravity(); // Vertical movement
            CalculateJump(); // Possibly overrides vertical

            MoveCharacter(); // Actually perform the axis movement

            HandleDead();

            HandleTeleport();
            HandleTeleportCD();

            HandlePipeCD();
        }
    }

    #region Setup

    [Header("SETUP")]
    [SerializeField] private PlayerAnimator _playerAnimator;
    [SerializeField] private SpriteRenderer _playerSprite;
    [SerializeField] public bool isAlive = true;
    [SerializeField] public GameObject popPrefab;
    float popYOffset = 0.8f;
    [SerializeField] public float delayToRespawn = 1f;
    private float currentDelayToRespawn = 0f;
    private Vector3 initialPosition;

    [Header("TELEPORT")]
    [SerializeField] public float delayToTeleport = 1f;
    private float currentDelayToTeleport = 0f;
    [SerializeField] public float delayToTeleportAgain = 1f;
    private float currentDelayToTeleportAgain = 0f;
    [SerializeField] public bool isTeleporting = false;
    [SerializeField] public bool canTeleport = true;
    [SerializeField] public Vector3 teleportTo;

    [Header("PIPE")]
    [SerializeField] float delayToEnterPipeAgain = 1f;
    float currentDelayToEnterPipeAgain = 0f;
    [SerializeField] bool isOnPipe = false;
    [SerializeField] bool canEnterPipe = true;
    [SerializeField] List<Vector3> pipePath;
    [SerializeField] float pipeSpeed = 2;
    [SerializeField] int pipePathIndex = 0;
    [SerializeField] int pipePathIndexTeleport = 2;

    private void Start()
    {
        this.initialPosition = this.transform.position;
        LoadSprite();
    }

    public void EnterPipe()
    {
        this.canEnterPipe = false;
        this.isOnPipe = true;
    }

    public void Teleport(Vector3 _teleportTo)
    {
        this.teleportTo = _teleportTo;
        this.isTeleporting = true;
    }

    private void LoadSprite()
    {
        _playerSprite.enabled = true;
        Sprite savedSprite = this.joystickIndex == JoystickIndex.Joystick1 ? SavedData.player1Sprite : SavedData.player2Sprite;

        if (savedSprite != null)
        {
            this._playerSprite.sprite = savedSprite;
        }
        else
        {
            if (this.joystickIndex == JoystickIndex.Joystick1)
            {
                SavedData.player1Sprite = this._playerSprite.sprite;
            }
            else
            {
                SavedData.player2Sprite = this._playerSprite.sprite;
            }
        }

        // DEBUG
        if (SavedData.player1InputType == null && SavedData.player2InputType == null && this.joystickIndex == JoystickIndex.Joystick1)
        {
            SavedData.player1InputType = InputType.Joystick1;
        }
    }

    #endregion

    #region Dead

    private void HandleDead()
    {
        if (this.isAlive) return;

        this.currentDelayToRespawn += 1 * Time.deltaTime;

        if (this.currentDelayToRespawn >= this.delayToRespawn)
        {
            SoundManager.Instance.PlayPlayerSpawn();
            this.currentDelayToRespawn = 0;
            LoadSprite();
            this.transform.position = this.initialPosition;
            this.isAlive = true;
        }
    }

    #endregion

    #region Teleport

    private void HandleTeleport()
    {
        if (!this.isTeleporting) return;

        this.currentDelayToTeleport += 1 * Time.deltaTime;

        if (this.currentDelayToTeleport >= this.delayToTeleport)
        {
            SoundManager.Instance.PlayPlayerSpawn();
            this.canTeleport = false;
            this.currentDelayToTeleport = 0;
            this.transform.position = this.teleportTo;
            this.isTeleporting = false;
        }
    }

    private void HandleTeleportCD()
    {
        if (this.canTeleport) return;

        this.currentDelayToTeleportAgain += 1 * Time.deltaTime;

        if (this.currentDelayToTeleportAgain >= this.delayToTeleportAgain)
        {
            this.currentDelayToTeleportAgain = 0;
            this.canTeleport = true;
        }
    }

    private void HandlePipeCD()
    {
        if (this.canEnterPipe) return;

        this.currentDelayToEnterPipeAgain += 1 * Time.deltaTime;

        if (this.currentDelayToEnterPipeAgain >= this.delayToEnterPipeAgain)
        {
            this.currentDelayToEnterPipeAgain = 0;
            this.canEnterPipe = true;
        }
    }

    #endregion

    #region Gather Input

    [Header("INPUTS")] [SerializeField] private float minHorizontal = 0.1f;
    [SerializeField] public JoystickIndex joystickIndex;

    private void GatherInput()
    {
        bool haveJoystick = this.joystickIndex == JoystickIndex.Joystick1 ? SavedData.player1InputType != null : SavedData.player2InputType != null;
        if (GameManager.Instance.gameState != GameState.GameRunning || !this.isAlive || this.isTeleporting || !haveJoystick)
        {
            Input = new FrameInput
            {
                JumpDown = false,
                JumpUp = false,
                X = 0
            };
            return;
        }

        float xInput = UnityEngine.Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Horizontal));
        xInput = xInput >= this.minHorizontal || xInput <= (this.minHorizontal * -1) ? xInput : 0;
        if (xInput == 0) xInput = UnityEngine.Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.HorizontalDPad));

        float yInput = UnityEngine.Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Vertical));
        yInput = yInput >= this.minHorizontal || yInput <= (this.minHorizontal * -1) ? yInput : 0;
        if (yInput == 0) yInput = UnityEngine.Input.GetAxisRaw(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.VerticalDPad));

        Input = new FrameInput
        {
            JumpDown = UnityEngine.Input.GetButtonDown(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Jump)),
            JumpUp = UnityEngine.Input.GetButtonUp(ControllerUtils.GetButtomName(this.joystickIndex, PlayerAction.Jump)),
            X = xInput,
            Y = yInput
        };
        if (Input.JumpDown)
        {
            _lastJumpPressed = Time.time;
        }
    }

    #endregion

    #region Collisions

    [Header("SPLASH")] [SerializeField] private GameObject splashRight;
    [SerializeField] private GameObject splashLeft;
    [SerializeField] private GameObject splashTop;
    [SerializeField] private GameObject splashDown;

    [Header("COLLISION")] [SerializeField] private Bounds _characterBounds;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private int _detectorCount = 3;
    [SerializeField] private float _detectionRayLength = 0.1f;
    [SerializeField] [Range(0.1f, 0.3f)] private float _rayBuffer = 0.1f; // Prevents side detectors hitting the ground

    private RayRange _raysUp, _raysRight, _raysDown, _raysLeft;
    public bool _colUp, _colRight, _colDown, _colLeft;

    public bool stuckInWall = false;

    private int _doorColision = 0;
    public int _platformColision = 0;
    private int _wallColision = 0;
    private int _coliderId = 0;

    private float _timeLeftGrounded;

    public bool onPlatform = false;
    GameObject movingPlatform = null;

    // We use these raycast checks for pre-collision information
    private void RunCollisionChecks()
    {
        if (!this.isAlive || this.isTeleporting) return;

        this._doorColision = 0;
        this._platformColision = 0;
        this._wallColision = 0;
        this._coliderId = 0;
        // Generate ray ranges. 
        CalculateRayRanged();

        // Ground
        LandingThisFrame = false;
        var groundedCheck = RunDetection(_raysDown, Direction.Down);
        if (_colDown && !groundedCheck) _timeLeftGrounded = Time.time; // Only trigger when first leaving
        else if (!_colDown && groundedCheck)
        {
            _coyoteUsable = true; // Only trigger when first touching
            LandingThisFrame = true;
        }

        _colDown = groundedCheck;

        // The rest
        _colUp = RunDetection(_raysUp, Direction.Top);
        _colLeft = RunDetection(_raysLeft, Direction.Left);
        _colRight = RunDetection(_raysRight, Direction.Right);

        if (this._doorColision >= 2 && _colUp)
        {
            PlayerStuck();
        }

        if (this._platformColision == 3 && !_colUp)
        {
            transform.position = Vector3.MoveTowards(transform.position, transform.position + Vector3.up, Time.deltaTime);
        }

        this.stuckInWall = this._wallColision >= 3 || (this._wallColision >= 2 && this._coliderId > 0);

        bool RunDetection(RayRange range, Direction direction)
        {
            bool floorCollider = false;
            bool floorColliderColtroller = false;
            bool movingPlatformCollision = false;
            bool doorColision = false;
            bool anyEncouter = false;
            foreach(Vector2 point in EvaluateRayPositions(range))
            {
                RaycastHit2D hit = Physics2D.Raycast(point, range.Dir, _detectionRayLength, _groundLayer);

                if (hit.collider != null)
                {
                    switch (hit.collider.gameObject.tag)
                    {
                        case "Floor":
                            if (direction == Direction.Down)
                            {
                                floorCollider = true;
                            }

                            if (!floorColliderColtroller)
                            {
                                floorColliderColtroller = true;
                                this._wallColision++;
                            }

                            if (this._coliderId == 0)
                            {
                                this._coliderId = hit.collider.gameObject.GetInstanceID();
                            } else if (this._coliderId != hit.collider.gameObject.GetInstanceID()) {
                                this._coliderId = -1;
                            }

                            GameObject splash = this.splashLeft;

                            switch (direction)
                            {
                                case Direction.Left:
                                    splash = this.splashLeft;
                                    break;
                                case Direction.Right:
                                    splash = this.splashRight;
                                    break;
                                case Direction.Top:
                                    splash = this.splashTop;
                                    break;
                                case Direction.Down:
                                    splash = this.splashDown;
                                    break;
                            }
                            hit.collider.gameObject.GetComponent<PlatformCollisionController>().PlayerCollision(this.joystickIndex, splash, direction);
                            break;
                        case "P1Door":
                            if (!doorColision 
                                && hit.collider.gameObject.GetComponent<DoorController>().currentYScale > hit.collider.gameObject.transform.localScale.y
                                && !hit.collider.gameObject.GetComponent<DoorController>().isOpen)
                            {
                                doorColision = true;
                                this._doorColision++;
                            }
                            break;
                        case "P2Door":
                            if (!doorColision 
                                && hit.collider.gameObject.GetComponent<DoorController>().currentYScale > hit.collider.gameObject.transform.localScale.y
                                && !hit.collider.gameObject.GetComponent<DoorController>().isOpen)
                            {
                                doorColision = true;
                                this._doorColision++;
                            }
                            break;

                        case "P1MovingPlatform":
                            if (!doorColision && direction != Direction.Down && hit.collider.gameObject.GetComponent<MovingPlatformController>().IsMoving())
                            {
                                doorColision = true;
                                this._doorColision++;
                                this._platformColision++;
                            }
                            if (direction == Direction.Down)
                            {
                                movingPlatformCollision = true;
                                movingPlatform = hit.collider.gameObject;
                            }
                            break;

                        case "P2MovingPlatform":
                            if (!doorColision && direction != Direction.Down && hit.collider.gameObject.GetComponent<MovingPlatformController>().IsMoving())
                            {
                                doorColision = true;
                                this._doorColision++;
                                this._platformColision++;
                            }
                            if (direction == Direction.Down)
                            {
                                movingPlatformCollision = true;
                                movingPlatform = hit.collider.gameObject;
                            }
                            break;
                        case "Pipe":
                            PipeController pipe = hit.collider.gameObject.GetComponent<PipeController>();
                            if (hit.collider.gameObject.GetComponent<PipeController>().WillEnter(Input.X, Input.Y) && this.canEnterPipe)
                            {
                                this.EnterPipe();
                                this.pipePath = pipe.GetPath();
                                this.pipePathIndex = 0;
                            }
                            break;
                    }
                    anyEncouter = true;
                }
            }

            if (direction == Direction.Down)
            {
                if (movingPlatformCollision && !floorCollider)
                {
                    this.onPlatform = true;
                    movingPlatform.GetComponent<MovingPlatformController>().AttachPlayer(this.gameObject);
                }
                else
                {
                    if (movingPlatform != null)
                    {
                        this.onPlatform = false;
                        this.movingPlatform.GetComponent<MovingPlatformController>().DettachPlayer();
                        this.movingPlatform = null;
                    }
                }
            }
            return anyEncouter;
        }
    }

    public void PlayerStuck()
    {
        SoundManager.Instance.PlayPlayerDeathCrushed();
        Vector3 pos = this._playerSprite.transform.position;
        pos.y += this.popYOffset;
        GameObject obj = Instantiate(popPrefab, pos, this._playerSprite.transform.rotation);
        _playerSprite.enabled = false;
        Destroy(obj, delayToRespawn);
        this.isAlive = false;
    }

    private void CalculateRayRanged()
    {
        // This is crying out for some kind of refactor. 
        var b = new Bounds(transform.position, _characterBounds.size);

        _raysDown = new RayRange(b.min.x + _rayBuffer, b.min.y, b.max.x - _rayBuffer, b.min.y, Vector2.down);
        _raysUp = new RayRange(b.min.x + _rayBuffer, b.max.y, b.max.x - _rayBuffer, b.max.y, Vector2.up);
        _raysLeft = new RayRange(b.min.x, b.min.y + _rayBuffer, b.min.x, b.max.y - _rayBuffer, Vector2.left);
        _raysRight = new RayRange(b.max.x, b.min.y + _rayBuffer, b.max.x, b.max.y - _rayBuffer, Vector2.right);
    }


    private IEnumerable<Vector2> EvaluateRayPositions(RayRange range)
    {
        for (var i = 0; i < _detectorCount; i++)
        {
            var t = (float)i / (_detectorCount - 1);
            yield return Vector2.Lerp(range.Start, range.End, t);
        }
    }

    private void OnDrawGizmos()
    {
        // Bounds
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + _characterBounds.center, _characterBounds.size);

        // Rays
        if (!Application.isPlaying)
        {
            CalculateRayRanged();
            Gizmos.color = Color.blue;
            foreach (var range in new List<RayRange> { _raysUp, _raysRight, _raysDown, _raysLeft })
            {
                foreach (var point in EvaluateRayPositions(range))
                {
                    Gizmos.DrawRay(point, range.Dir * _detectionRayLength);
                }
            }
        }

        if (!Application.isPlaying) return;

        // Draw the future position. Handy for visualizing gravity
        Gizmos.color = Color.red;
        var move = new Vector3(_currentHorizontalSpeed, _currentVerticalSpeed) * Time.deltaTime;
        Gizmos.DrawWireCube(transform.position + move, _characterBounds.size);
    }

    #endregion


    #region Walk

    [Header("WALKING")] [SerializeField] private float _acceleration = 90;
    [SerializeField] private float _moveClamp = 13;
    [SerializeField] private float _deAcceleration = 60f;
    [SerializeField] private float _apexBonus = 2;

    private void CalculateWalk()
    {
        if (Input.X != 0)
        {
            // Set horizontal move speed
            _currentHorizontalSpeed += Input.X * _acceleration * Time.deltaTime;

            // clamped by max frame movement
            _currentHorizontalSpeed = Mathf.Clamp(_currentHorizontalSpeed, -_moveClamp, _moveClamp);

            // Apply bonus at the apex of a jump
            var apexBonus = Mathf.Sign(Input.X) * _apexBonus * _apexPoint;
            _currentHorizontalSpeed += apexBonus * Time.deltaTime;
        }
        else
        {
            // No input. Let's slow the character down
            _currentHorizontalSpeed = Mathf.MoveTowards(_currentHorizontalSpeed, 0, _deAcceleration * Time.deltaTime);
        }

        if (_currentHorizontalSpeed > 0 && _colRight || _currentHorizontalSpeed < 0 && _colLeft)
        {
            // Don't walk through walls
            _currentHorizontalSpeed = 0;
        }

        if (_currentHorizontalSpeed != 0)
        {
            this.currentIntervalToPlayMoveSound = 0;

            if (this.playMoveSound)
            {
                this.playMoveSound = false;
                SoundManager.Instance.PlayPlayerMove();
            }
        }
    }

    #endregion

    #region Gravity

    [Header("GRAVITY")] [SerializeField] private float _fallClamp = -40f;
    [SerializeField] private float _minFallSpeed = 80f;
    [SerializeField] private float _maxFallSpeed = 120f;
    private float _fallSpeed;

    private void CalculateGravity()
    {
        if (_colDown)
        {
            // Move out of the ground
            if (_currentVerticalSpeed < 0) _currentVerticalSpeed = 0;
        }
        else
        {
            // Add downward force while ascending if we ended the jump early
            var fallSpeed = _endedJumpEarly && _currentVerticalSpeed > 0 ? _fallSpeed * _jumpEndEarlyGravityModifier : _fallSpeed;

            // Fall
            _currentVerticalSpeed -= fallSpeed * Time.deltaTime;

            // Clamp
            if (_currentVerticalSpeed < _fallClamp) _currentVerticalSpeed = _fallClamp;
        }
    }

    #endregion

    #region Jump

    [Header("JUMPING")] [SerializeField] private float _jumpHeight = 30;
    [SerializeField] private float _jumpApexThreshold = 10f;
    [SerializeField] private float _coyoteTimeThreshold = 0.1f;
    [SerializeField] private float _jumpBuffer = 0.1f;
    [SerializeField] private float _jumpEndEarlyGravityModifier = 3;
    private bool _coyoteUsable;
    private bool _endedJumpEarly = true;
    private float _apexPoint; // Becomes 1 at the apex of a jump
    private float _lastJumpPressed;
    private bool CanUseCoyote => _coyoteUsable && !_colDown && _timeLeftGrounded + _coyoteTimeThreshold > Time.time;
    private bool HasBufferedJump => _colDown && _lastJumpPressed + _jumpBuffer > Time.time;

    private void CalculateJumpApex()
    {
        if (!_colDown)
        {
            // Gets stronger the closer to the top of the jump
            _apexPoint = Mathf.InverseLerp(_jumpApexThreshold, 0, Mathf.Abs(Velocity.y));
            _fallSpeed = Mathf.Lerp(_minFallSpeed, _maxFallSpeed, _apexPoint);
        }
        else
        {
            _apexPoint = 0;
        }
    }

    private void CalculateJump()
    {
        if (!this.playJumpSound)
        {
            this.currentIntervalToPlayJumpSound += Time.deltaTime;
            if (this.currentIntervalToPlayJumpSound >= this.intervalToPlayJumpSound)
            {
                this.currentIntervalToPlayJumpSound = 0;
                this.playJumpSound = true;
            }
        }

        // Jump if: grounded or within coyote threshold || sufficient jump buffer
        if (Input.JumpDown && CanUseCoyote || HasBufferedJump)
        {
            _currentVerticalSpeed = _jumpHeight;
            _endedJumpEarly = false;
            _coyoteUsable = false;
            _timeLeftGrounded = float.MinValue;
            JumpingThisFrame = true;

            if (this.playJumpSound)
            {
                this.playJumpSound = false;
                SoundManager.Instance.PlayPlayerJump();
            }
        }
        else
        {
            JumpingThisFrame = false;
        }

        // End the jump early if button released
        if (!_colDown && Input.JumpUp && !_endedJumpEarly && Velocity.y > 0)
        {
            // _currentVerticalSpeed = 0;
            _endedJumpEarly = true;
        }

        if (_colUp)
        {
            if (_currentVerticalSpeed > 0) _currentVerticalSpeed = 0;
        }
    }

    #endregion

    #region Move

    [Header("MOVE")]
    [SerializeField, Tooltip("Raising this value increases collision accuracy at the cost of performance.")]
    private int _freeColliderIterations = 10;

    private Vector3 previousPosition;

    // We cast our bounds before moving to avoid future collisions
    private void MoveCharacter()
    {
        if (!this.isAlive) return;
        if (_currentHorizontalSpeed == 0 && _currentVerticalSpeed == 0)
        {
            if (!this.playMoveSound)
            {
                this.currentIntervalToPlayMoveSound += Time.deltaTime;
                if (this.currentIntervalToPlayMoveSound >= this.intervalToPlayMoveSound)
                {
                    this.currentIntervalToPlayMoveSound = 0;
                    this.playMoveSound = true;
                }
            }
            return;
        }

        var pos = transform.position;
        RawMovement = new Vector3(_currentHorizontalSpeed, _currentVerticalSpeed); // Used externally
        var move = RawMovement * Time.deltaTime;
        var furthestPoint = pos + move;

        // check furthest movement. If nothing hit, move and don't do extra checks
        var hit = Physics2D.OverlapBox(furthestPoint, _characterBounds.size, 0, _groundLayer);
        if (!hit)
        {
            transform.position += move;
            this.previousPosition = transform.position;
            return;
        }

        if (this.stuckInWall)
        {
            transform.position = this.previousPosition;
        }

        // otherwise increment away from current pos; see what closest position we can move to
        var positionToMoveTo = transform.position;
        for (int i = 1; i < _freeColliderIterations; i++)
        {
            // increment to check all but furthestPoint - we did that already
            var t = (float)i / _freeColliderIterations;
            var posToTry = Vector2.Lerp(pos, furthestPoint, t);

            var tryHit = Physics2D.OverlapBox(posToTry, _characterBounds.size, 0, _groundLayer);
            if (tryHit)
            {
                transform.position = positionToMoveTo;
                this.previousPosition = transform.position;

                // We've landed on a corner or hit our head on a ledge. Nudge the player gently
                if (i == 1 && !hit.gameObject.tag.Contains("Door"))
                {
                    if (_currentVerticalSpeed < 0) _currentVerticalSpeed = 0;
                    var dir = transform.position - hit.transform.position;
                    transform.position += dir.normalized * move.magnitude;
                    this.previousPosition = transform.position;
                }

                return;
            }

            positionToMoveTo = posToTry;
        }

        transform.position = Vector3.MoveTowards(transform.position, hit.transform.position, Time.deltaTime);
        /*var dirFallback = hit.transform.position - transform.position;
        transform.position += dirFallback.normalized * move.magnitude;*/
        this.previousPosition = transform.position;
    }

    #endregion
}