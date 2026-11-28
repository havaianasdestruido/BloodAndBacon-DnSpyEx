using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Blood
{
	// Token: 0x02000060 RID: 96
	public class Cursor
	{
		// Token: 0x06000376 RID: 886 RVA: 0x000D5CB0 File Offset: 0x000D3EB0
		public void LoadContent(ContentManager content, GraphicsDevice device, ref Model model1, ref Model doorModel, ref Model model2)
		{
			this.gr = device;
			this.Position = new Vector2((float)this.gr.Viewport.Width, (float)this.gr.Viewport.Height) / 2f;
			this.pickedTriangle = new Vector3[3];
			this.pickedTriangle[0] = Vector3.Zero;
			this.pickedTriangle[1] = Vector3.Zero;
			this.pickedTriangle[2] = Vector3.Zero;
			this.tagDataDoor = (Dictionary<string, object>)doorModel.Tag;
			this.doorVertices = (Vector3[])this.tagDataDoor["Vertices"];
			this.tagData = (Dictionary<string, object>)model1.Tag;
			this.boundingSphere = (BoundingSphere)this.tagData["BoundingSphere"];
			this.vertices = (Vector3[])this.tagData["Vertices"];
			this.tagData2 = (Dictionary<string, object>)model2.Tag;
			this.vertices1 = (Vector3[])this.tagData["Vertices"];
			this.vertices2 = (Vector3[])this.tagData2["Vertices"];
			this.minLength = this.vertices1.Length;
			this.maxLength = this.vertices1.Length + this.vertices2.Length;
			Array.Resize<Vector3>(ref this.vertices, this.vertices1.Length + this.vertices2.Length);
			for (int i = 0; i < this.vertices1.Length; i++)
			{
				this.vertices[i] = this.vertices1[i];
			}
			for (int j = 0; j < this.vertices2.Length; j++)
			{
				this.vertices[j + this.vertices1.Length] = this.vertices2[j];
			}
			this.myBox = new BoundingBox(Vector3.Zero, Vector3.Up);
			this.myTarget = new BoundingSphere(Vector3.Zero, 5f);
			this.bvhVerticesMin = Cursor.BuildBvh(this.vertices, 0, this.minLength);
			this.bvhVerticesExtra = Cursor.BuildBvh(this.vertices, this.minLength, this.maxLength - this.minLength);
			this.bvhDoor = Cursor.BuildBvh(this.doorVertices, 0, this.doorVertices.Length);
			this.adjVertices = null;
			this.adjDoor = null;
			this.adjGenericCache = null;
			this.bvhGenericCache = null;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000D5EEC File Offset: 0x000D40EC
		public void addTriangles()
		{
			this.vertLength = this.maxLength;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x000D5EFA File Offset: 0x000D40FA
		public void delTriangles()
		{
			this.vertLength = this.minLength;
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000D5F08 File Offset: 0x000D4108
		public void addTunnel(Model tunnel, ref Model door1, ref Model crypt)
		{
			this.tagDataTunnel = (Dictionary<string, object>)tunnel.Tag;
			this.tunnelvertices3 = (Vector3[])this.tagDataTunnel["Vertices"];
			this.minLength = this.vertices1.Length + this.tunnelvertices3.Length;
			this.maxLength = this.vertices1.Length + this.tunnelvertices3.Length + this.vertices2.Length;
			this.vertLength = this.maxLength;
			Array.Resize<Vector3>(ref this.vertices, this.vertices1.Length + this.vertices2.Length + this.tunnelvertices3.Length);
			for (int i = 0; i < this.vertices1.Length; i++)
			{
				this.vertices[i] = this.vertices1[i];
			}
			for (int j = 0; j < this.tunnelvertices3.Length; j++)
			{
				this.vertices[j + this.vertices1.Length] = this.tunnelvertices3[j];
			}
			for (int k = 0; k < this.vertices2.Length; k++)
			{
				this.vertices[k + this.vertices1.Length + this.tunnelvertices3.Length] = this.vertices2[k];
			}
			this.tagDataDoor1 = (Dictionary<string, object>)door1.Tag;
			this.door1Vertices = (Vector3[])this.tagDataDoor1["Vertices"];
			this.tagDataDoor2 = (Dictionary<string, object>)crypt.Tag;
			this.cryptVertices = (Vector3[])this.tagDataDoor2["Vertices"];
			this.bvhVerticesMin = Cursor.BuildBvh(this.vertices, 0, this.minLength);
			this.bvhVerticesExtra = Cursor.BuildBvh(this.vertices, this.minLength, this.maxLength - this.minLength);
			this.bvhTunnel = Cursor.BuildBvh(this.tunnelvertices3, 0, this.tunnelvertices3.Length);
			this.bvhDoor1 = Cursor.BuildBvh(this.door1Vertices, 0, this.door1Vertices.Length);
			this.bvhCrypt = Cursor.BuildBvh(this.cryptVertices, 0, this.cryptVertices.Length);
			this.adjVertices = null;
			this.adjGenericCache = null;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000D60C0 File Offset: 0x000D42C0
		public void addTunnel2(Model tunnel, ref Model door1, ref Model door2, ref Model crypt, ref Model crypt2)
		{
			this.tagDataTunnel = (Dictionary<string, object>)tunnel.Tag;
			this.tunnelvertices3 = (Vector3[])this.tagDataTunnel["Vertices"];
			this.tagDataDoor1 = (Dictionary<string, object>)door1.Tag;
			this.door1Vertices = (Vector3[])this.tagDataDoor1["Vertices"];
			this.tagDataDoorH = (Dictionary<string, object>)door2.Tag;
			this.door2Vertices = (Vector3[])this.tagDataDoorH["Vertices"];
			this.tagDataDoor2 = (Dictionary<string, object>)crypt.Tag;
			this.cryptVertices = (Vector3[])this.tagDataDoor2["Vertices"];
			this.tagDataDoor3 = (Dictionary<string, object>)crypt2.Tag;
			this.cryptVertices2 = (Vector3[])this.tagDataDoor3["Vertices"];
			this.bvhTunnel = Cursor.BuildBvh(this.tunnelvertices3, 0, this.tunnelvertices3.Length);
			this.bvhDoor1 = Cursor.BuildBvh(this.door1Vertices, 0, this.door1Vertices.Length);
			this.bvhDoor2 = Cursor.BuildBvh(this.door2Vertices, 0, this.door2Vertices.Length);
			this.bvhCrypt = Cursor.BuildBvh(this.cryptVertices, 0, this.cryptVertices.Length);
			this.bvhCrypt2 = Cursor.BuildBvh(this.cryptVertices2, 0, this.cryptVertices2.Length);
			this.adjGenericCache = null;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x000D61B0 File Offset: 0x000D43B0
		public float? hitBox(Vector3 nearPoint, Vector3 farPoint, Vector3 min, Vector3 max)
		{
			this.direction = farPoint - nearPoint;
			this.direction.Normalize();
			this.ray.Position = nearPoint;
			this.ray.Direction = this.direction;
			this.myBox.Min = min;
			this.myBox.Max = max;
			return this.myBox.Intersects(this.ray);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000D621C File Offset: 0x000D441C
		public float? hitSphere(Vector3 nearPoint, Vector3 farPoint, Vector3 cent, float radius)
		{
			this.direction = farPoint - nearPoint;
			this.direction.Normalize();
			this.ray.Position = nearPoint;
			this.ray.Direction = this.direction;
			this.myTarget.Center = cent;
			this.myTarget.Radius = radius;
			return this.myTarget.Intersects(this.ray);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000D6288 File Offset: 0x000D4488
		public float? hitSphere2(Vector3 nearPoint, Vector3 farPoint, Vector3 cent, float radius)
		{
			this.direction = farPoint - nearPoint;
			this.direction.Normalize();
			this.ray.Position = nearPoint;
			this.ray.Direction = this.direction;
			this.rayDir = this.ray.Direction;
			this.rayPos = this.ray.Position;
			this.myTarget.Center = cent;
			this.myTarget.Radius = radius;
			return this.myTarget.Intersects(this.ray);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000D6318 File Offset: 0x000D4518
		public Ray CalculateCursorRay(Matrix projectionMatrix, Matrix viewMatrix)
		{
			this.nearSource = new Vector3(this.Position, 0f);
			this.farSource = new Vector3(this.Position, 1f);
			this.nearPoint = this.gr.Viewport.Unproject(this.nearSource, projectionMatrix, viewMatrix, Matrix.Identity);
			this.farPoint = this.gr.Viewport.Unproject(this.farSource, projectionMatrix, viewMatrix, Matrix.Identity);
			this.direction = this.farPoint - this.nearPoint;
			this.direction.Normalize();
			this.ray.Direction = this.direction;
			this.ray.Position = this.nearPoint;
			return this.ray;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x000D63E8 File Offset: 0x000D45E8
		public void RayIntersectsModel3(Ray ray, Matrix modelTransform, Matrix doorTransform)
		{
			Matrix matrix = modelTransform;
			this.inverseTransform = Matrix.Invert(modelTransform);
			ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
			this.isDoor = false;
			if (this.boundingSphere.Intersects(ray) == null)
			{
				this.closestIntersection = 10000f;
				return;
			}
			this.closestIntersection = 10000f;
			this.IntersectVertices(ref ray, ref modelTransform);
			this.inverseTransform = Matrix.Invert(doorTransform);
			ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
			modelTransform = matrix;
			modelTransform *= doorTransform;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.doorVertices, this.bvhDoor, ref this.isDoor);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x000D66DC File Offset: 0x000D48DC
		public void RayInteresectGeneric(Ray ray, Matrix myTransform, ref Vector3[] verts, ref bool mybool)
		{
			this.inverseTransform = Matrix.Invert(myTransform);
			ray.Position = Vector3.Transform(this.rayPos, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(this.rayDir, this.inverseTransform);
			if (this.boundingSphere.Intersects(ray) != null || this.ignorebounds)
			{
				Matrix matrix = myTransform;
				Cursor.MeshBvh bvh = this.GetOrBuildBvh(verts);
				this.IntersectMeshCloser(ref ray, ref matrix, verts, bvh, ref mybool);
			}
			this.ignorebounds = false;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x000D6834 File Offset: 0x000D4A34
		public void RayIntersectsModel2(Ray ray, Matrix modelTransform, Matrix doorTransform, Matrix doorTransform1, Matrix doorTransform2, Matrix doorTransform3, Matrix cryptTransform)
		{
			this.rayDir = (this.rayPos = (this.pickedTriangle[0] = (this.pickedTriangle[1] = (this.pickedTriangle[2] = Vector3.Zero))));
			this.rayDir = ray.Direction;
			this.rayPos = ray.Position;
			Matrix matrix = modelTransform;
			this.inverseTransform = Matrix.Invert(modelTransform);
			ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
			this.isDoor = false;
			this.isDoor1 = false;
			this.isDoor2 = false;
			this.isDoor3 = false;
			this.isCrypt = false;
			if (this.boundingSphere.Intersects(ray) == null)
			{
				this.closestIntersection = 10000f;
				return;
			}
			this.closestIntersection = 10000f;
			this.IntersectVertices(ref ray, ref modelTransform);
			this.inverseTransform = Matrix.Invert(doorTransform);
			ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
			modelTransform = matrix;
			modelTransform *= doorTransform;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.doorVertices, this.bvhDoor, ref this.isDoor);
			this.inverseTransform = Matrix.Invert(doorTransform1);
			ray.Position = Vector3.Transform(this.rayPos, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(this.rayDir, this.inverseTransform);
			modelTransform = doorTransform1;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.door1Vertices, this.bvhDoor1, ref this.isDoor1);
			this.inverseTransform = Matrix.Invert(doorTransform2);
			ray.Position = Vector3.Transform(this.rayPos, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(this.rayDir, this.inverseTransform);
			modelTransform = doorTransform2;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.door1Vertices, this.bvhDoor1, ref this.isDoor2);
			this.inverseTransform = Matrix.Invert(doorTransform3);
			ray.Position = Vector3.Transform(this.rayPos, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(this.rayDir, this.inverseTransform);
			modelTransform = doorTransform3;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.door1Vertices, this.bvhDoor1, ref this.isDoor3);
			this.inverseTransform = Matrix.Invert(cryptTransform);
			ray.Position = Vector3.Transform(this.rayPos, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(this.rayDir, this.inverseTransform);
			modelTransform = cryptTransform;
			this.IntersectMeshCloser(ref ray, ref modelTransform, this.cryptVertices, this.bvhCrypt, ref this.isCrypt);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000D70C8 File Offset: 0x000D52C8
		public void RayIntersectsModel(Ray ray, Matrix modelTransform, Matrix doorTransform, bool checkDoor)
		{
			this.rayDir = (this.rayPos = (this.pickedTriangle[0] = (this.pickedTriangle[1] = (this.pickedTriangle[2] = Vector3.Zero))));
			this.rayDir = ray.Direction;
			this.rayPos = ray.Position;
			this.inverseTransform = Matrix.Invert(modelTransform);
			ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
			ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
			this.isDoor = false;
			this.isDoor1 = false;
			this.isDoor2 = false;
			this.isDoor3 = false;
			this.isCrypt = false;
			if (this.boundingSphere.Intersects(ray) == null)
			{
				this.closestIntersection = 10000f;
				return;
			}
			this.closestIntersection = 10000f;
			this.IntersectVertices(ref ray, ref modelTransform);
			if (checkDoor)
			{
				this.inverseTransform = Matrix.Invert(doorTransform);
				ray.Position = Vector3.Transform(ray.Position, this.inverseTransform);
				ray.Direction = Vector3.TransformNormal(ray.Direction, this.inverseTransform);
				modelTransform *= doorTransform;
				this.IntersectMeshCloser(ref ray, ref modelTransform, this.doorVertices, this.bvhDoor, ref this.isDoor);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000D7444 File Offset: 0x000D5644
		private static void RayIntersectsTriangle(ref Ray ray, ref Vector3 vertex1, ref Vector3 vertex2, ref Vector3 vertex3, out float result)
		{
			Vector3.Subtract(ref vertex2, ref vertex1, out Cursor.edge1);
			Vector3.Subtract(ref vertex3, ref vertex1, out Cursor.edge2);
			Vector3 vector;
			Vector3.Cross(ref ray.Direction, ref Cursor.edge2, out vector);
			Vector3.Dot(ref Cursor.edge1, ref vector, out Cursor.determinant);
			if (Cursor.determinant > -1E-45f && Cursor.determinant < 1E-45f)
			{
				result = 10000f;
				return;
			}
			Cursor.inverseDeterminant = 1f / Cursor.determinant;
			Vector3.Subtract(ref ray.Position, ref vertex1, out Cursor.distanceVector);
			Vector3.Dot(ref Cursor.distanceVector, ref vector, out Cursor.triangleU);
			Cursor.triangleU *= Cursor.inverseDeterminant;
			if (Cursor.triangleU < 0f || Cursor.triangleU > 1f)
			{
				result = 10000f;
				return;
			}
			Vector3.Cross(ref Cursor.distanceVector, ref Cursor.edge1, out Cursor.distanceCrossEdge1);
			Vector3.Dot(ref ray.Direction, ref Cursor.distanceCrossEdge1, out Cursor.triangleV);
			Cursor.triangleV *= Cursor.inverseDeterminant;
			if (Cursor.triangleV < 0f || Cursor.triangleU + Cursor.triangleV > 1f)
			{
				result = 10000f;
				return;
			}
			Vector3.Dot(ref Cursor.edge2, ref Cursor.distanceCrossEdge1, out Cursor.rayDistance);
			Cursor.rayDistance *= Cursor.inverseDeterminant;
			if (Cursor.rayDistance < 0f)
			{
				result = 10000f;
				return;
			}
			result = Cursor.rayDistance;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x000D75B4 File Offset: 0x000D57B4
		public void findAdjacent(bool isDoor, Matrix modelTransform, Matrix doorTransform, Vector3 a, Vector3 b, Vector3 c, out Vector3 found)
		{
			found = Vector3.Zero;
			if (isDoor)
			{
				Matrix combined = modelTransform * doorTransform;
				if (this.doorVertices.Length < 72)
				{
					this.FindAdjacentLinear(this.doorVertices, this.doorVertices.Length, combined, a, b, c, out found);
					return;
				}
				if (this.adjDoor == null || this.adjDoor.Verts != this.doorVertices || this.adjDoor.Length != this.doorVertices.Length || this.adjDoor.Transform != combined)
				{
					this.adjDoor = Cursor.BuildEdgeAdjacency(this.doorVertices, this.doorVertices.Length, combined);
				}
				this.LookupAdjacent(this.adjDoor, this.doorVertices.Length, a, b, c, out found);
				return;
			}
			int cacheLen = (this.vertLength > this.maxLength) ? this.vertLength : this.maxLength;
			if (cacheLen < 72)
			{
				this.FindAdjacentLinear(this.vertices, this.vertLength, modelTransform, a, b, c, out found);
				return;
			}
			if (this.adjVertices == null || this.adjVertices.Verts != this.vertices || this.adjVertices.Length < cacheLen || this.adjVertices.Transform != modelTransform)
			{
				this.adjVertices = Cursor.BuildEdgeAdjacency(this.vertices, cacheLen, modelTransform);
			}
			this.LookupAdjacent(this.adjVertices, this.vertLength, a, b, c, out found);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x000D7A08 File Offset: 0x000D5C08
		public void findAdjacentGen(ref Vector3[] vertices, Matrix modelTransform, Vector3 a, Vector3 b, Vector3 c, out Vector3 found)
		{
			found = Vector3.Zero;
			if (vertices.Length < 72)
			{
				this.FindAdjacentLinear(vertices, vertices.Length, modelTransform, a, b, c, out found);
				return;
			}
			if (this.adjGenericCache == null)
			{
				this.adjGenericCache = new Dictionary<Vector3[], Cursor.EdgeAdjacency>();
			}
			Cursor.EdgeAdjacency adj;
			if (!this.adjGenericCache.TryGetValue(vertices, out adj) || adj.Length != vertices.Length || adj.Transform != modelTransform)
			{
				adj = Cursor.BuildEdgeAdjacency(vertices, vertices.Length, modelTransform);
				this.adjGenericCache[vertices] = adj;
			}
			this.LookupAdjacent(adj, vertices.Length, a, b, c, out found);
		}

		private void FindAdjacentLinear(Vector3[] verts, int length, Matrix transform, Vector3 a, Vector3 b, Vector3 c, out Vector3 found)
		{
			found = Vector3.Zero;
			for (int k = 0; k < length; k += 3)
			{
				this.v1 = Vector3.Transform(verts[k], transform);
				this.v2 = Vector3.Transform(verts[k + 1], transform);
				this.v3 = Vector3.Transform(verts[k + 2], transform);
				if ((!(a != this.v1) || !(a != this.v2) || !(a != this.v3)) && (!(b != this.v1) || !(b != this.v2) || !(b != this.v3)) && !(c == this.v1) && !(c == this.v2) && !(c == this.v3))
				{
					if (a == this.v2 && b == this.v3)
					{
						found = this.v1;
						return;
					}
					if (b == this.v2 && a == this.v3)
					{
						found = this.v1;
						return;
					}
					if (a == this.v1 && b == this.v3)
					{
						found = this.v2;
						return;
					}
					if (b == this.v1 && a == this.v3)
					{
						found = this.v2;
						return;
					}
					if (a == this.v1 && b == this.v2)
					{
						found = this.v3;
						return;
					}
					if (b == this.v1 && a == this.v2)
					{
						found = this.v3;
						return;
					}
				}
			}
		}

		private void LookupAdjacent(Cursor.EdgeAdjacency adj, int activeLength, Vector3 a, Vector3 b, Vector3 c, out Vector3 found)
		{
			found = Vector3.Zero;
			List<int> tris;
			if (!adj.Edges.TryGetValue(new Cursor.EdgeKey(a, b), out tris))
			{
				return;
			}
			Vector3[] verts = adj.Verts;
			Matrix transform = adj.Transform;
			for (int k = 0; k < tris.Count; k++)
			{
				int idx = tris[k];
				if (idx >= activeLength)
				{
					break;
				}
				this.v1 = Vector3.Transform(verts[idx], transform);
				this.v2 = Vector3.Transform(verts[idx + 1], transform);
				this.v3 = Vector3.Transform(verts[idx + 2], transform);
				if ((!(a != this.v1) || !(a != this.v2) || !(a != this.v3)) && (!(b != this.v1) || !(b != this.v2) || !(b != this.v3)) && !(c == this.v1) && !(c == this.v2) && !(c == this.v3))
				{
					if (a == this.v2 && b == this.v3)
					{
						found = this.v1;
						return;
					}
					if (b == this.v2 && a == this.v3)
					{
						found = this.v1;
						return;
					}
					if (a == this.v1 && b == this.v3)
					{
						found = this.v2;
						return;
					}
					if (b == this.v1 && a == this.v3)
					{
						found = this.v2;
						return;
					}
					if (a == this.v1 && b == this.v2)
					{
						found = this.v3;
						return;
					}
					if (b == this.v1 && a == this.v2)
					{
						found = this.v3;
						return;
					}
				}
			}
		}

		private static Cursor.EdgeAdjacency BuildEdgeAdjacency(Vector3[] verts, int length, Matrix transform)
		{
			Dictionary<Cursor.EdgeKey, List<int>> edges = new Dictionary<Cursor.EdgeKey, List<int>>(length);
			for (int k = 0; k < length; k += 3)
			{
				Vector3 p1 = Vector3.Transform(verts[k], transform);
				Vector3 p2 = Vector3.Transform(verts[k + 1], transform);
				Vector3 p3 = Vector3.Transform(verts[k + 2], transform);
				Cursor.AddEdgeEntry(edges, new Cursor.EdgeKey(p1, p2), k);
				Cursor.AddEdgeEntry(edges, new Cursor.EdgeKey(p2, p3), k);
				Cursor.AddEdgeEntry(edges, new Cursor.EdgeKey(p1, p3), k);
			}
			Cursor.EdgeAdjacency adj = new Cursor.EdgeAdjacency();
			adj.Verts = verts;
			adj.Length = length;
			adj.Transform = transform;
			adj.Edges = edges;
			return adj;
		}

		private static void AddEdgeEntry(Dictionary<Cursor.EdgeKey, List<int>> edges, Cursor.EdgeKey key, int triOffset)
		{
			List<int> list;
			if (!edges.TryGetValue(key, out list))
			{
				list = new List<int>(2);
				list.Add(triOffset);
				edges.Add(key, list);
				return;
			}
			if (list[list.Count - 1] != triOffset)
			{
				list.Add(triOffset);
			}
		}

		private Cursor.MeshBvh GetOrBuildBvh(Vector3[] verts)
		{
			if (verts == null || verts.Length < 72)
			{
				return null;
			}
			if (verts == this.tunnelvertices3 && this.bvhTunnel != null && this.bvhTunnel.SourceLength == verts.Length)
			{
				return this.bvhTunnel;
			}
			if (verts == this.doorVertices && this.bvhDoor != null && this.bvhDoor.SourceLength == verts.Length)
			{
				return this.bvhDoor;
			}
			if (verts == this.door1Vertices && this.bvhDoor1 != null && this.bvhDoor1.SourceLength == verts.Length)
			{
				return this.bvhDoor1;
			}
			if (verts == this.door2Vertices && this.bvhDoor2 != null && this.bvhDoor2.SourceLength == verts.Length)
			{
				return this.bvhDoor2;
			}
			if (verts == this.cryptVertices && this.bvhCrypt != null && this.bvhCrypt.SourceLength == verts.Length)
			{
				return this.bvhCrypt;
			}
			if (verts == this.cryptVertices2 && this.bvhCrypt2 != null && this.bvhCrypt2.SourceLength == verts.Length)
			{
				return this.bvhCrypt2;
			}
			if (this.bvhGenericCache == null)
			{
				this.bvhGenericCache = new Dictionary<Vector3[], Cursor.MeshBvh>();
			}
			Cursor.MeshBvh bvh;
			if (!this.bvhGenericCache.TryGetValue(verts, out bvh) || (bvh != null && bvh.SourceLength != verts.Length))
			{
				bvh = Cursor.BuildBvh(verts, 0, verts.Length);
				this.bvhGenericCache[verts] = bvh;
			}
			return bvh;
		}

		private void IntersectVertices(ref Ray ray, ref Matrix modelTransform)
		{
			bool foundHit = false;
			float bestDist = float.PositiveInfinity;
			int bestTri = int.MaxValue;
			if (this.vertLength == this.minLength)
			{
				if (this.bvhVerticesMin != null && this.bvhVerticesMin.SourceLength == this.vertices.Length)
				{
					this.QueryBvhFirst(this.bvhVerticesMin, this.vertices, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
				else
				{
					Cursor.ScanRangeFirst(this.vertices, 0, this.vertLength, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
			}
			else if (this.vertLength == this.maxLength)
			{
				if (this.bvhVerticesMin != null && this.bvhVerticesMin.SourceLength == this.vertices.Length)
				{
					this.QueryBvhFirst(this.bvhVerticesMin, this.vertices, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
				else
				{
					Cursor.ScanRangeFirst(this.vertices, 0, this.minLength, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
				if (this.bvhVerticesExtra != null && this.bvhVerticesExtra.SourceLength == this.vertices.Length)
				{
					this.QueryBvhFirst(this.bvhVerticesExtra, this.vertices, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
				else
				{
					Cursor.ScanRangeFirst(this.vertices, this.minLength, this.maxLength, ref ray, ref foundHit, ref bestDist, ref bestTri);
				}
			}
			else
			{
				Cursor.ScanRangeFirst(this.vertices, 0, this.vertLength, ref ray, ref foundHit, ref bestDist, ref bestTri);
			}
			if (foundHit)
			{
				this.closestIntersection = bestDist;
				Vector3.Transform(ref this.vertices[bestTri], ref modelTransform, out this.pickedTriangle[0]);
				Vector3.Transform(ref this.vertices[bestTri + 1], ref modelTransform, out this.pickedTriangle[1]);
				Vector3.Transform(ref this.vertices[bestTri + 2], ref modelTransform, out this.pickedTriangle[2]);
			}
		}

		private void IntersectMeshCloser(ref Ray ray, ref Matrix modelTransform, Vector3[] verts, Cursor.MeshBvh bvh, ref bool hitFlag)
		{
			if (bvh == null || bvh.SourceLength != verts.Length || this.closestIntersection > 10000f)
			{
				this.i = 0;
				while (this.i < verts.Length)
				{
					Cursor.RayIntersectsTriangle(ref ray, ref verts[this.i], ref verts[this.i + 1], ref verts[this.i + 2], out this.intersection);
					if (this.intersection < this.closestIntersection)
					{
						this.closestIntersection = this.intersection;
						Vector3.Transform(ref verts[this.i], ref modelTransform, out this.pickedTriangle[0]);
						Vector3.Transform(ref verts[this.i + 1], ref modelTransform, out this.pickedTriangle[1]);
						Vector3.Transform(ref verts[this.i + 2], ref modelTransform, out this.pickedTriangle[2]);
						hitFlag = true;
					}
					this.i += 3;
				}
				return;
			}
			bool improved = false;
			float bestDist = this.closestIntersection;
			int bestTri = int.MaxValue;
			this.QueryBvhCloser(bvh, verts, ref ray, ref improved, ref bestDist, ref bestTri);
			if (improved)
			{
				this.closestIntersection = bestDist;
				Vector3.Transform(ref verts[bestTri], ref modelTransform, out this.pickedTriangle[0]);
				Vector3.Transform(ref verts[bestTri + 1], ref modelTransform, out this.pickedTriangle[1]);
				Vector3.Transform(ref verts[bestTri + 2], ref modelTransform, out this.pickedTriangle[2]);
				hitFlag = true;
			}
		}

		private static void ScanRangeFirst(Vector3[] verts, int start, int end, ref Ray ray, ref bool foundHit, ref float bestDist, ref int bestTri)
		{
			for (int k = start; k < end; k += 3)
			{
				float hit;
				Cursor.RayIntersectsTriangle(ref ray, ref verts[k], ref verts[k + 1], ref verts[k + 2], out hit);
				if (hit != 10000f && (!foundHit || hit < bestDist || (hit == bestDist && k < bestTri)))
				{
					foundHit = true;
					bestDist = hit;
					bestTri = k;
				}
			}
		}

		private void QueryBvhFirst(Cursor.MeshBvh bvh, Vector3[] verts, ref Ray ray, ref bool foundHit, ref float bestDist, ref int bestTri)
		{
			Cursor.BvhNode[] nodes = bvh.Nodes;
			int[] triOffsets = bvh.TriOffsets;
			float ox = ray.Position.X;
			float oy = ray.Position.Y;
			float oz = ray.Position.Z;
			float dx = ray.Direction.X;
			float dy = ray.Direction.Y;
			float dz = ray.Direction.Z;
			bool zeroX = dx > -1E-20f && dx < 1E-20f;
			bool zeroY = dy > -1E-20f && dy < 1E-20f;
			bool zeroZ = dz > -1E-20f && dz < 1E-20f;
			float invX = zeroX ? 0f : (1f / dx);
			float invY = zeroY ? 0f : (1f / dy);
			float invZ = zeroZ ? 0f : (1f / dz);
			float maxDist = foundHit ? bestDist : float.PositiveInfinity;
			float rootT;
			if (!Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[0], maxDist, out rootT))
			{
				return;
			}
			int[] stack = this.bvhStack;
			float[] stackDist = this.bvhStackDist;
			int sp = 0;
			stack[sp] = 0;
			stackDist[sp] = rootT;
			sp++;
			while (sp > 0)
			{
				sp--;
				float nodeT = stackDist[sp];
				if (nodeT > maxDist)
				{
					continue;
				}
				int nodeIdx = stack[sp];
				int count = nodes[nodeIdx].Count;
				if (count > 0)
				{
					int first = nodes[nodeIdx].First;
					int end = first + count;
					for (int k = first; k < end; k++)
					{
						int triIdx = triOffsets[k];
						float hit;
						Cursor.RayIntersectsTriangle(ref ray, ref verts[triIdx], ref verts[triIdx + 1], ref verts[triIdx + 2], out hit);
						if (hit != 10000f && (!foundHit || hit < bestDist || (hit == bestDist && triIdx < bestTri)))
						{
							foundHit = true;
							bestDist = hit;
							bestTri = triIdx;
							maxDist = hit;
						}
					}
				}
				else
				{
					int leftIdx = nodes[nodeIdx].First;
					int rightIdx = -count;
					float tL;
					bool hitL = Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[leftIdx], maxDist, out tL);
					float tR;
					bool hitR = Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[rightIdx], maxDist, out tR);
					if (hitL && hitR)
					{
						if (tL <= tR)
						{
							stack[sp] = rightIdx;
							stackDist[sp] = tR;
							sp++;
							stack[sp] = leftIdx;
							stackDist[sp] = tL;
							sp++;
						}
						else
						{
							stack[sp] = leftIdx;
							stackDist[sp] = tL;
							sp++;
							stack[sp] = rightIdx;
							stackDist[sp] = tR;
							sp++;
						}
					}
					else if (hitL)
					{
						stack[sp] = leftIdx;
						stackDist[sp] = tL;
						sp++;
					}
					else if (hitR)
					{
						stack[sp] = rightIdx;
						stackDist[sp] = tR;
						sp++;
					}
				}
			}
		}

		private void QueryBvhCloser(Cursor.MeshBvh bvh, Vector3[] verts, ref Ray ray, ref bool improved, ref float bestDist, ref int bestTri)
		{
			Cursor.BvhNode[] nodes = bvh.Nodes;
			int[] triOffsets = bvh.TriOffsets;
			float ox = ray.Position.X;
			float oy = ray.Position.Y;
			float oz = ray.Position.Z;
			float dx = ray.Direction.X;
			float dy = ray.Direction.Y;
			float dz = ray.Direction.Z;
			bool zeroX = dx > -1E-20f && dx < 1E-20f;
			bool zeroY = dy > -1E-20f && dy < 1E-20f;
			bool zeroZ = dz > -1E-20f && dz < 1E-20f;
			float invX = zeroX ? 0f : (1f / dx);
			float invY = zeroY ? 0f : (1f / dy);
			float invZ = zeroZ ? 0f : (1f / dz);
			float rootT;
			if (!Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[0], bestDist, out rootT))
			{
				return;
			}
			int[] stack = this.bvhStack;
			float[] stackDist = this.bvhStackDist;
			int sp = 0;
			stack[sp] = 0;
			stackDist[sp] = rootT;
			sp++;
			while (sp > 0)
			{
				sp--;
				float nodeT = stackDist[sp];
				if (nodeT > bestDist)
				{
					continue;
				}
				int nodeIdx = stack[sp];
				int count = nodes[nodeIdx].Count;
				if (count > 0)
				{
					int first = nodes[nodeIdx].First;
					int end = first + count;
					for (int k = first; k < end; k++)
					{
						int triIdx = triOffsets[k];
						float hit;
						Cursor.RayIntersectsTriangle(ref ray, ref verts[triIdx], ref verts[triIdx + 1], ref verts[triIdx + 2], out hit);
						if (hit < bestDist || (improved && hit == bestDist && triIdx < bestTri))
						{
							improved = true;
							bestDist = hit;
							bestTri = triIdx;
						}
					}
				}
				else
				{
					int leftIdx = nodes[nodeIdx].First;
					int rightIdx = -count;
					float tL;
					bool hitL = Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[leftIdx], bestDist, out tL);
					float tR;
					bool hitR = Cursor.RayIntersectsBox(ox, oy, oz, invX, invY, invZ, zeroX, zeroY, zeroZ, ref nodes[rightIdx], bestDist, out tR);
					if (hitL && hitR)
					{
						if (tL <= tR)
						{
							stack[sp] = rightIdx;
							stackDist[sp] = tR;
							sp++;
							stack[sp] = leftIdx;
							stackDist[sp] = tL;
							sp++;
						}
						else
						{
							stack[sp] = leftIdx;
							stackDist[sp] = tL;
							sp++;
							stack[sp] = rightIdx;
							stackDist[sp] = tR;
							sp++;
						}
					}
					else if (hitL)
					{
						stack[sp] = leftIdx;
						stackDist[sp] = tL;
						sp++;
					}
					else if (hitR)
					{
						stack[sp] = rightIdx;
						stackDist[sp] = tR;
						sp++;
					}
				}
			}
		}

		private static bool RayIntersectsBox(float ox, float oy, float oz, float invX, float invY, float invZ, bool zeroX, bool zeroY, bool zeroZ, ref Cursor.BvhNode node, float maxDist, out float entryDist)
		{
			float tmin = 0f;
			float tmax = maxDist;
			if (zeroX)
			{
				if (ox < node.MinX || ox > node.MaxX)
				{
					entryDist = 0f;
					return false;
				}
			}
			else
			{
				float t1 = (node.MinX - ox) * invX;
				float t2 = (node.MaxX - ox) * invX;
				if (t1 > t2)
				{
					float tmp = t1;
					t1 = t2;
					t2 = tmp;
				}
				if (t1 > tmin)
				{
					tmin = t1;
				}
				if (t2 < tmax)
				{
					tmax = t2;
				}
				if (tmin > tmax)
				{
					entryDist = 0f;
					return false;
				}
			}
			if (zeroY)
			{
				if (oy < node.MinY || oy > node.MaxY)
				{
					entryDist = 0f;
					return false;
				}
			}
			else
			{
				float t1 = (node.MinY - oy) * invY;
				float t2 = (node.MaxY - oy) * invY;
				if (t1 > t2)
				{
					float tmp = t1;
					t1 = t2;
					t2 = tmp;
				}
				if (t1 > tmin)
				{
					tmin = t1;
				}
				if (t2 < tmax)
				{
					tmax = t2;
				}
				if (tmin > tmax)
				{
					entryDist = 0f;
					return false;
				}
			}
			if (zeroZ)
			{
				if (oz < node.MinZ || oz > node.MaxZ)
				{
					entryDist = 0f;
					return false;
				}
			}
			else
			{
				float t1 = (node.MinZ - oz) * invZ;
				float t2 = (node.MaxZ - oz) * invZ;
				if (t1 > t2)
				{
					float tmp = t1;
					t1 = t2;
					t2 = tmp;
				}
				if (t1 > tmin)
				{
					tmin = t1;
				}
				if (t2 < tmax)
				{
					tmax = t2;
				}
				if (tmin > tmax)
				{
					entryDist = 0f;
					return false;
				}
			}
			entryDist = tmin;
			return true;
		}

		private static Cursor.MeshBvh BuildBvh(Vector3[] verts, int startOffset, int length)
		{
			if (verts == null || length < 72)
			{
				return null;
			}
			int triCount = length / 3;
			int[] triOrder = new int[triCount];
			float[] tMinX = new float[triCount];
			float[] tMinY = new float[triCount];
			float[] tMinZ = new float[triCount];
			float[] tMaxX = new float[triCount];
			float[] tMaxY = new float[triCount];
			float[] tMaxZ = new float[triCount];
			float[] cx = new float[triCount];
			float[] cy = new float[triCount];
			float[] cz = new float[triCount];
			for (int t = 0; t < triCount; t++)
			{
				triOrder[t] = t;
				int vi = startOffset + t * 3;
				Vector3 p0 = verts[vi];
				Vector3 p1 = verts[vi + 1];
				Vector3 p2 = verts[vi + 2];
				float minX = p0.X;
				if (p1.X < minX) minX = p1.X;
				if (p2.X < minX) minX = p2.X;
				float maxX = p0.X;
				if (p1.X > maxX) maxX = p1.X;
				if (p2.X > maxX) maxX = p2.X;
				float minY = p0.Y;
				if (p1.Y < minY) minY = p1.Y;
				if (p2.Y < minY) minY = p2.Y;
				float maxY = p0.Y;
				if (p1.Y > maxY) maxY = p1.Y;
				if (p2.Y > maxY) maxY = p2.Y;
				float minZ = p0.Z;
				if (p1.Z < minZ) minZ = p1.Z;
				if (p2.Z < minZ) minZ = p2.Z;
				float maxZ = p0.Z;
				if (p1.Z > maxZ) maxZ = p1.Z;
				if (p2.Z > maxZ) maxZ = p2.Z;
				tMinX[t] = minX;
				tMinY[t] = minY;
				tMinZ[t] = minZ;
				tMaxX[t] = maxX;
				tMaxY[t] = maxY;
				tMaxZ[t] = maxZ;
				cx[t] = (minX + maxX) * 0.5f;
				cy[t] = (minY + maxY) * 0.5f;
				cz[t] = (minZ + maxZ) * 0.5f;
			}
			Cursor.BvhNode[] nodes = new Cursor.BvhNode[triCount * 2];
			int nodeCount = 0;
			Cursor.BuildBvhNode(nodes, ref nodeCount, triOrder, tMinX, tMinY, tMinZ, tMaxX, tMaxY, tMaxZ, cx, cy, cz, 0, triCount, 0);
			if (nodeCount < nodes.Length)
			{
				Array.Resize<Cursor.BvhNode>(ref nodes, nodeCount);
			}
			int[] triOffsets = new int[triCount];
			for (int t = 0; t < triCount; t++)
			{
				triOffsets[t] = startOffset + triOrder[t] * 3;
			}
			Cursor.MeshBvh bvh = new Cursor.MeshBvh();
			bvh.Nodes = nodes;
			bvh.TriOffsets = triOffsets;
			bvh.SourceLength = verts.Length;
			return bvh;
		}

		private static int BuildBvhNode(Cursor.BvhNode[] nodes, ref int nodeCount, int[] triOrder, float[] tMinX, float[] tMinY, float[] tMinZ, float[] tMaxX, float[] tMaxY, float[] tMaxZ, float[] cx, float[] cy, float[] cz, int start, int count, int depth)
		{
			int nodeIdx = nodeCount++;
			float minX = float.PositiveInfinity;
			float minY = float.PositiveInfinity;
			float minZ = float.PositiveInfinity;
			float maxX = float.NegativeInfinity;
			float maxY = float.NegativeInfinity;
			float maxZ = float.NegativeInfinity;
			float cMinX = float.PositiveInfinity;
			float cMinY = float.PositiveInfinity;
			float cMinZ = float.PositiveInfinity;
			float cMaxX = float.NegativeInfinity;
			float cMaxY = float.NegativeInfinity;
			float cMaxZ = float.NegativeInfinity;
			int end = start + count;
			for (int k = start; k < end; k++)
			{
				int t = triOrder[k];
				if (tMinX[t] < minX) minX = tMinX[t];
				if (tMinY[t] < minY) minY = tMinY[t];
				if (tMinZ[t] < minZ) minZ = tMinZ[t];
				if (tMaxX[t] > maxX) maxX = tMaxX[t];
				if (tMaxY[t] > maxY) maxY = tMaxY[t];
				if (tMaxZ[t] > maxZ) maxZ = tMaxZ[t];
				if (cx[t] < cMinX) cMinX = cx[t];
				if (cy[t] < cMinY) cMinY = cy[t];
				if (cz[t] < cMinZ) cMinZ = cz[t];
				if (cx[t] > cMaxX) cMaxX = cx[t];
				if (cy[t] > cMaxY) cMaxY = cy[t];
				if (cz[t] > cMaxZ) cMaxZ = cz[t];
			}
			float maxAbs = Math.Abs(minX);
			float a = Math.Abs(maxX);
			if (a > maxAbs) maxAbs = a;
			a = Math.Abs(minY);
			if (a > maxAbs) maxAbs = a;
			a = Math.Abs(maxY);
			if (a > maxAbs) maxAbs = a;
			a = Math.Abs(minZ);
			if (a > maxAbs) maxAbs = a;
			a = Math.Abs(maxZ);
			if (a > maxAbs) maxAbs = a;
			float pad = maxAbs * 1E-5f;
			if (pad < 1E-3f)
			{
				pad = 1E-3f;
			}
			nodes[nodeIdx].MinX = minX - pad;
			nodes[nodeIdx].MinY = minY - pad;
			nodes[nodeIdx].MinZ = minZ - pad;
			nodes[nodeIdx].MaxX = maxX + pad;
			nodes[nodeIdx].MaxY = maxY + pad;
			nodes[nodeIdx].MaxZ = maxZ + pad;
			if (count <= 4 || depth >= 56)
			{
				nodes[nodeIdx].First = start;
				nodes[nodeIdx].Count = count;
				return nodeIdx;
			}
			int mid;
			if (depth >= 32)
			{
				mid = start + (count >> 1);
			}
			else
			{
				float ex = cMaxX - cMinX;
				float ey = cMaxY - cMinY;
				float ez = cMaxZ - cMinZ;
				int axis = 0;
				float extent = ex;
				float splitPos = (cMinX + cMaxX) * 0.5f;
				if (ey > extent)
				{
					axis = 1;
					extent = ey;
					splitPos = (cMinY + cMaxY) * 0.5f;
				}
				if (ez > extent)
				{
					axis = 2;
					extent = ez;
					splitPos = (cMinZ + cMaxZ) * 0.5f;
				}
				if (extent <= 0f)
				{
					mid = start + (count >> 1);
				}
				else
				{
					int left = start;
					int right = end - 1;
					while (left <= right)
					{
						int t = triOrder[left];
						float c = (axis == 0) ? cx[t] : ((axis == 1) ? cy[t] : cz[t]);
						if (c < splitPos)
						{
							left++;
						}
						else
						{
							int tmp = triOrder[left];
							triOrder[left] = triOrder[right];
							triOrder[right] = tmp;
							right--;
						}
					}
					mid = left;
					if (mid == start || mid == end)
					{
						mid = start + (count >> 1);
					}
				}
			}
			int leftChild = Cursor.BuildBvhNode(nodes, ref nodeCount, triOrder, tMinX, tMinY, tMinZ, tMaxX, tMaxY, tMaxZ, cx, cy, cz, start, mid - start, depth + 1);
			int rightChild = Cursor.BuildBvhNode(nodes, ref nodeCount, triOrder, tMinX, tMinY, tMinZ, tMaxX, tMaxY, tMaxZ, cx, cy, cz, mid, end - mid, depth + 1);
			nodes[nodeIdx].First = leftChild;
			nodes[nodeIdx].Count = -rightChild;
			return nodeIdx;
		}

		private struct BvhNode
		{
			public float MinX;
			public float MinY;
			public float MinZ;
			public float MaxX;
			public float MaxY;
			public float MaxZ;
			public int First;
			public int Count;
		}

		private sealed class MeshBvh
		{
			public Cursor.BvhNode[] Nodes;
			public int[] TriOffsets;
			public int SourceLength;
		}

		private struct EdgeKey : IEquatable<Cursor.EdgeKey>
		{
			public readonly float X1;
			public readonly float Y1;
			public readonly float Z1;
			public readonly float X2;
			public readonly float Y2;
			public readonly float Z2;

			public EdgeKey(Vector3 p1, Vector3 p2)
			{
				float ax = (p1.X == 0f) ? 0f : p1.X;
				float ay = (p1.Y == 0f) ? 0f : p1.Y;
				float az = (p1.Z == 0f) ? 0f : p1.Z;
				float bx = (p2.X == 0f) ? 0f : p2.X;
				float by = (p2.Y == 0f) ? 0f : p2.Y;
				float bz = (p2.Z == 0f) ? 0f : p2.Z;
				if (ax < bx || (ax == bx && (ay < by || (ay == by && az <= bz))))
				{
					this.X1 = ax;
					this.Y1 = ay;
					this.Z1 = az;
					this.X2 = bx;
					this.Y2 = by;
					this.Z2 = bz;
				}
				else
				{
					this.X1 = bx;
					this.Y1 = by;
					this.Z1 = bz;
					this.X2 = ax;
					this.Y2 = ay;
					this.Z2 = az;
				}
			}

			public bool Equals(Cursor.EdgeKey other)
			{
				return this.X1 == other.X1 && this.Y1 == other.Y1 && this.Z1 == other.Z1 && this.X2 == other.X2 && this.Y2 == other.Y2 && this.Z2 == other.Z2;
			}

			public override bool Equals(object obj)
			{
				return obj is Cursor.EdgeKey && this.Equals((Cursor.EdgeKey)obj);
			}

			public override int GetHashCode()
			{
				int h = this.X1.GetHashCode();
				h = h * 397 ^ this.Y1.GetHashCode();
				h = h * 397 ^ this.Z1.GetHashCode();
				h = h * 397 ^ this.X2.GetHashCode();
				h = h * 397 ^ this.Y2.GetHashCode();
				h = h * 397 ^ this.Z2.GetHashCode();
				return h;
			}
		}

		private sealed class EdgeAdjacency
		{
			public Vector3[] Verts;
			public int Length;
			public Matrix Transform;
			public Dictionary<Cursor.EdgeKey, List<int>> Edges;
		}

		// Token: 0x04000E72 RID: 3698
		private const float CursorSpeed = 250f;

		// Token: 0x04000E73 RID: 3699
		private GraphicsDevice gr;

		// Token: 0x04000E74 RID: 3700
		public bool ignorebounds;

		// Token: 0x04000E75 RID: 3701
		public Vector2 Position;

		// Token: 0x04000E76 RID: 3702
		public Vector3 rayPos = Vector3.Zero;

		// Token: 0x04000E77 RID: 3703
		public Vector3 rayDir = Vector3.Zero;

		// Token: 0x04000E78 RID: 3704
		public bool isTunnel;

		// Token: 0x04000E79 RID: 3705
		public bool isDoor;

		// Token: 0x04000E7A RID: 3706
		public bool isDoor1;

		// Token: 0x04000E7B RID: 3707
		public bool isDoor2;

		// Token: 0x04000E7C RID: 3708
		public bool isDoor3;

		// Token: 0x04000E7D RID: 3709
		public bool isCrypt;

		// Token: 0x04000E7E RID: 3710
		public bool isCrypt2;

		// Token: 0x04000E7F RID: 3711
		public float closestIntersection = float.MaxValue;

		// Token: 0x04000E80 RID: 3712
		public Vector3[] pickedTriangle;

		// Token: 0x04000E81 RID: 3713
		private Matrix inverseTransform;

		// Token: 0x04000E82 RID: 3714
		private Dictionary<string, object> tagData;

		// Token: 0x04000E83 RID: 3715
		private Dictionary<string, object> tagData2;

		// Token: 0x04000E84 RID: 3716
		private Dictionary<string, object> tagDataDoor;

		// Token: 0x04000E85 RID: 3717
		private Dictionary<string, object> tagDataTunnel;

		// Token: 0x04000E86 RID: 3718
		private Dictionary<string, object> tagDataDoor1;

		// Token: 0x04000E87 RID: 3719
		private Dictionary<string, object> tagDataDoor2;

		// Token: 0x04000E88 RID: 3720
		private Dictionary<string, object> tagDataDoor3;

		// Token: 0x04000E89 RID: 3721
		private Dictionary<string, object> tagDataDoorH;

		// Token: 0x04000E8A RID: 3722
		private BoundingSphere boundingSphere;

		// Token: 0x04000E8B RID: 3723
		public Vector3[] vertices;

		// Token: 0x04000E8C RID: 3724
		public Vector3[] vertices1;

		// Token: 0x04000E8D RID: 3725
		public Vector3[] vertices2;

		// Token: 0x04000E8E RID: 3726
		public Vector3[] doorVertices;

		// Token: 0x04000E8F RID: 3727
		public Vector3[] tunnelvertices3;

		// Token: 0x04000E90 RID: 3728
		public Vector3[] door1Vertices;

		// Token: 0x04000E91 RID: 3729
		public Vector3[] cryptVertices;

		// Token: 0x04000E92 RID: 3730
		public Vector3[] cryptVertices2;

		// Token: 0x04000E93 RID: 3731
		public Vector3[] door2Vertices;

		// Token: 0x04000E94 RID: 3732
		private int vertLength;

		// Token: 0x04000E95 RID: 3733
		private int maxLength;

		// Token: 0x04000E96 RID: 3734
		private int minLength;

		// Token: 0x04000E97 RID: 3735
		private float intersection;

		// Token: 0x04000E98 RID: 3736
		private static Vector3 edge1;

		// Token: 0x04000E99 RID: 3737
		private static Vector3 edge2;

		// Token: 0x04000E9A RID: 3738
		private static float determinant;

		// Token: 0x04000E9B RID: 3739
		private static float inverseDeterminant;

		// Token: 0x04000E9C RID: 3740
		private static Vector3 distanceVector;

		// Token: 0x04000E9D RID: 3741
		private static float triangleU;

		// Token: 0x04000E9E RID: 3742
		private static Vector3 distanceCrossEdge1;

		// Token: 0x04000E9F RID: 3743
		private static float triangleV;

		// Token: 0x04000EA0 RID: 3744
		private static float rayDistance;

		// Token: 0x04000EA1 RID: 3745
		private Vector3 v1;

		// Token: 0x04000EA2 RID: 3746
		private Vector3 v2;

		// Token: 0x04000EA3 RID: 3747
		private Vector3 v3;

		// Token: 0x04000EA4 RID: 3748
		private Vector3 nearSource;

		// Token: 0x04000EA5 RID: 3749
		private Vector3 farSource;

		// Token: 0x04000EA6 RID: 3750
		private Vector3 nearPoint;

		// Token: 0x04000EA7 RID: 3751
		private Vector3 farPoint;

		// Token: 0x04000EA8 RID: 3752
		private Vector3 direction;

		// Token: 0x04000EA9 RID: 3753
		private Ray ray;

		// Token: 0x04000EAA RID: 3754
		private int i;

		// Token: 0x04000EAB RID: 3755
		private BoundingBox myBox;

		// Token: 0x04000EAC RID: 3756
		private BoundingSphere myTarget;

		private Cursor.MeshBvh bvhVerticesMin;

		private Cursor.MeshBvh bvhVerticesExtra;

		private Cursor.MeshBvh bvhDoor;

		private Cursor.MeshBvh bvhTunnel;

		private Cursor.MeshBvh bvhDoor1;

		private Cursor.MeshBvh bvhDoor2;

		private Cursor.MeshBvh bvhCrypt;

		private Cursor.MeshBvh bvhCrypt2;

		private Dictionary<Vector3[], Cursor.MeshBvh> bvhGenericCache;

		private int[] bvhStack = new int[128];

		private float[] bvhStackDist = new float[128];

		private Cursor.EdgeAdjacency adjVertices;

		private Cursor.EdgeAdjacency adjDoor;

		private Dictionary<Vector3[], Cursor.EdgeAdjacency> adjGenericCache;
	}
}
