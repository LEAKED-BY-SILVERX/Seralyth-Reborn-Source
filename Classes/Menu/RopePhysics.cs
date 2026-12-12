using System;
using GorillaLocomotion;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012F RID: 303
	public class RopePhysics : MonoBehaviour
	{
		// Token: 0x06000EDE RID: 3806 RVA: 0x000B5116 File Offset: 0x000B3316
		private void Awake()
		{
			this.lr = base.GetComponent<LineRenderer>();
			this.pointCount = this.lr.positionCount;
			if (this.pointCount < 2)
			{
				Object.Destroy(this);
				return;
			}
			this.InitializeRope();
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x000B514C File Offset: 0x000B334C
		private void InitializeRope()
		{
			this.points = new Vector3[this.pointCount];
			this.prevPoints = new Vector3[this.pointCount];
			this.accelerations = new Vector3[this.pointCount];
			for (int i = 0; i < this.pointCount; i++)
			{
				this.points[i] = this.lr.GetPosition(i);
				this.prevPoints[i] = this.points[i];
				this.accelerations[i] = Vector3.zero;
			}
			if (this.pinStart)
			{
				this.startPosition = this.points[0];
			}
			if (this.pinEnd)
			{
				this.endPosition = this.points[this.pointCount - 1];
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x000B521C File Offset: 0x000B341C
		private void FixedUpdate()
		{
			float fixedDeltaTime = Time.fixedDeltaTime;
			this.Simulate(fixedDeltaTime);
			this.UpdateLineRenderer();
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000B523C File Offset: 0x000B343C
		private void Simulate(float dt)
		{
			for (int i = 0; i < this.pointCount; i++)
			{
				if ((i != 0 || !this.pinStart) && (i != this.pointCount - 1 || !this.pinEnd))
				{
					Vector3 a = (this.points[i] - this.prevPoints[i]) / dt;
					Vector3 b = -a * this.airResistance;
					Vector3 a2 = Vector3.down * this.gravity * this.mass;
					this.accelerations[i] = (a2 + b) / this.mass;
					Vector3 vector = this.points[i] + a * dt * this.damping + this.accelerations[i] * dt * dt;
					if (this.enableCollisions)
					{
						vector = this.HandleCollision(this.points[i], vector);
					}
					this.prevPoints[i] = this.points[i];
					this.points[i] = vector;
				}
			}
			for (int j = 0; j < this.solverIterations; j++)
			{
				this.ApplyConstraints();
			}
			if (this.pinStart)
			{
				this.points[0] = this.startPosition;
				this.prevPoints[0] = this.points[0];
			}
			if (!this.pinEnd)
			{
				return;
			}
			this.points[this.pointCount - 1] = this.endPosition;
			this.prevPoints[this.pointCount - 1] = this.points[this.pointCount - 1];
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000B5410 File Offset: 0x000B3610
		private void ApplyConstraints()
		{
			for (int i = 0; i < this.pointCount - 1; i++)
			{
				Vector3 a = this.points[i + 1] - this.points[i];
				float magnitude = a.magnitude;
				if (magnitude != 0f)
				{
					float num = (magnitude - this.segmentLength) / magnitude;
					Vector3 vector = a * (num * 0.5f * this.stiffness);
					bool flag = i == 0 && this.pinStart;
					bool flag2 = i == this.pointCount - 2 && this.pinEnd;
					if (!flag)
					{
						if (!flag2)
						{
							this.points[i] += vector;
							this.points[i + 1] -= vector;
						}
						else
						{
							this.points[i] += vector * 2f;
						}
					}
					else if (!flag2)
					{
						this.points[i + 1] -= vector * 2f;
					}
				}
			}
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x000B554C File Offset: 0x000B374C
		private Vector3 HandleCollision(Vector3 oldPos, Vector3 newPos)
		{
			Vector3 vector = newPos - oldPos;
			float magnitude = vector.magnitude;
			RaycastHit raycastHit;
			if (magnitude < 0.001f || !Physics.SphereCast(oldPos, this.collisionRadius, vector.normalized, out raycastHit, magnitude, GTPlayer.Instance.locomotionEnabledLayers))
			{
				return newPos;
			}
			return raycastHit.point + raycastHit.normal * this.collisionRadius;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000B55B8 File Offset: 0x000B37B8
		private void UpdateLineRenderer()
		{
			this.lr.SetPositions(this.points);
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x000B55CC File Offset: 0x000B37CC
		public void ApplyForceToPoint(int pointIndex, Vector3 force)
		{
			if (pointIndex < 0 || pointIndex >= this.pointCount)
			{
				return;
			}
			Vector3 a = force / this.mass;
			this.points[pointIndex] += a * Time.fixedDeltaTime * Time.fixedDeltaTime;
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000B5628 File Offset: 0x000B3828
		public void ApplyImpulseToPoint(int pointIndex, Vector3 impulse)
		{
			if (pointIndex < 0 || pointIndex >= this.pointCount)
			{
				return;
			}
			Vector3 a = impulse / this.mass;
			this.points[pointIndex] += a * Time.fixedDeltaTime;
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x000B5677 File Offset: 0x000B3877
		public void SetStartPosition(Vector3 pos)
		{
			this.startPosition = pos;
			if (!this.pinStart)
			{
				return;
			}
			this.points[0] = pos;
			this.prevPoints[0] = pos;
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x000B56A3 File Offset: 0x000B38A3
		public void SetEndPosition(Vector3 pos)
		{
			this.endPosition = pos;
			if (!this.pinEnd)
			{
				return;
			}
			this.points[this.pointCount - 1] = pos;
			this.prevPoints[this.pointCount - 1] = pos;
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x000B56DD File Offset: 0x000B38DD
		public void GrabPoint(int pointIndex, Vector3 position)
		{
			if (pointIndex < 0 || pointIndex >= this.pointCount)
			{
				return;
			}
			this.points[pointIndex] = position;
			this.prevPoints[pointIndex] = position;
		}

		// Token: 0x04000818 RID: 2072
		public float segmentLength = 0.5f;

		// Token: 0x04000819 RID: 2073
		private readonly int solverIterations = 50;

		// Token: 0x0400081A RID: 2074
		private readonly float gravity = 9.81f;

		// Token: 0x0400081B RID: 2075
		private readonly float damping = 0.98f;

		// Token: 0x0400081C RID: 2076
		private readonly float mass = 1f;

		// Token: 0x0400081D RID: 2077
		private readonly bool pinStart = true;

		// Token: 0x0400081E RID: 2078
		private readonly bool pinEnd = true;

		// Token: 0x0400081F RID: 2079
		private Vector3 startPosition;

		// Token: 0x04000820 RID: 2080
		private Vector3 endPosition;

		// Token: 0x04000821 RID: 2081
		private readonly float airResistance = 0.02f;

		// Token: 0x04000822 RID: 2082
		private readonly float stiffness = 1f;

		// Token: 0x04000823 RID: 2083
		private readonly bool enableCollisions;

		// Token: 0x04000824 RID: 2084
		private readonly float collisionRadius = 0.1f;

		// Token: 0x04000825 RID: 2085
		private LineRenderer lr;

		// Token: 0x04000826 RID: 2086
		private Vector3[] points;

		// Token: 0x04000827 RID: 2087
		private Vector3[] prevPoints;

		// Token: 0x04000828 RID: 2088
		private Vector3[] accelerations;

		// Token: 0x04000829 RID: 2089
		private int pointCount;
	}
}
