// GUARD PERCEPTION — what the guard knows about the player, updated once per frame by GuardBrain (step 1, Sense).
// A plain C# class, not a component: GuardBrain creates it in Awake with its sensors.
//   Sense(dt)        : VisionSensor measures how visible the player is, SuspicionMeter fills or drains with it;
//                      while the player is in sight, their position becomes the last known position and the
//                      point of interest.
//   Receive(point)   : a noise, radio call or found body: "go and look at this point" (sets HasNewStimulus).
//   Hear(point)      : a noise that other guards answer: only worth a look in that direction (sets HasDistantNoise).
//   Notice(point, s) : somebody comes in: look there with a first suspicion s (RoomEntryAlert).
//   ClearStimulus()  : the brain has read the flags this frame.
using Axiom.Player;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardPerception
    {
        private readonly VisionSensor vision;
        private readonly SuspicionMeter suspicion;
        private readonly StealthTarget target;

        public Vector3 PointOfInterest { get; private set; }       // last thing seen or heard
        public Vector3 LastKnownPlayerPosition { get; private set; }
        public bool HasNewStimulus { get; private set; }
        public Vector3 HeardPoint { get; private set; }            // a noise that others look after
        public bool HasDistantNoise { get; private set; }

        public GuardPerception(VisionSensor vision, SuspicionMeter suspicion, StealthTarget target)
        {
            this.vision = vision;
            this.suspicion = suspicion;
            this.target = target;
        }

        public void Sense(float deltaTime)
        {
            vision.Sense();
            suspicion.Tick(vision.Visibility, deltaTime);
            if (!vision.CanSeeTarget) return;
            LastKnownPlayerPosition = target.Position;
            PointOfInterest = target.Position;
        }

        public void Receive(Vector3 point)
        {
            PointOfInterest = point;
            HasNewStimulus = true;
        }

        public void Hear(Vector3 point)
        {
            HeardPoint = point;
            HasDistantNoise = true;
        }

        public void Notice(Vector3 point, float startSuspicion)
        {
            PointOfInterest = point;
            suspicion.RaiseTo(startSuspicion);
        }

        public void ClearStimulus() => HasNewStimulus = HasDistantNoise = false;
    }
}
