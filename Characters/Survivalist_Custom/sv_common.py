import bpy, bmesh, math
from mathutils import Vector, Matrix
from mathutils.kdtree import KDTree

ARM = "Armature"


def arm():
    return bpy.data.objects[ARM]


def mat(name, rgb, rough=0.6, metal=0.0, alpha=1.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (rgb[0], rgb[1], rgb[2], 1)
    b.inputs["Roughness"].default_value = rough
    b.inputs["Metallic"].default_value = metal
    b.inputs["Alpha"].default_value = alpha
    m.diffuse_color = (rgb[0], rgb[1], rgb[2], alpha)
    return m


def set_mat(obj, m, slot=None):
    if slot is None:
        obj.data.materials.clear()
        obj.data.materials.append(m)
    else:
        obj.data.materials[slot] = m


def link(obj):
    col = bpy.context.scene.collection
    if obj.name not in col.objects:
        col.objects.link(obj)


def skin_to_armature(obj):
    obj.parent = arm()
    obj.matrix_parent_inverse = arm().matrix_world.inverted()
    for m in list(obj.modifiers):
        if m.type == 'ARMATURE':
            obj.modifiers.remove(m)
    mod = obj.modifiers.new("Armature", 'ARMATURE')
    mod.object = arm()


def rigid(obj, bone):
    """100% weight to one bone (rigid equipment)."""
    for g in list(obj.vertex_groups):
        obj.vertex_groups.remove(g)
    vg = obj.vertex_groups.new(name=bone)
    vg.add([v.index for v in obj.data.vertices], 1.0, 'REPLACE')
    skin_to_armature(obj)


def gradient_weights(obj, spec):
    """spec: list of (z, {bone: w}) sorted by z, linearly blended on vertex height (world z)."""
    for g in list(obj.vertex_groups):
        obj.vertex_groups.remove(g)
    names = set()
    for _, d in spec:
        names |= set(d)
    vgs = {n: obj.vertex_groups.new(name=n) for n in names}
    for v in obj.data.vertices:
        z = (obj.matrix_world @ v.co).z
        if z <= spec[0][0]:
            w = spec[0][1]
        elif z >= spec[-1][0]:
            w = spec[-1][1]
        else:
            for i in range(1, len(spec)):
                if z <= spec[i][0]:
                    t = (z - spec[i - 1][0]) / (spec[i][0] - spec[i - 1][0])
                    w = {n: spec[i - 1][1].get(n, 0) * (1 - t) + spec[i][1].get(n, 0) * t for n in names}
                    break
        for n, val in w.items():
            if val > 1e-4:
                vgs[n].add([v.index], val, 'REPLACE')
    skin_to_armature(obj)


def mesh_from_bm(name, bm):
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    ob = bpy.data.objects.new(name, me)
    link(ob)
    for p in me.polygons:
        p.use_smooth = True
    return ob


def ellipsoid(name, center, scale, seg=24, rings=12):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=rings, radius=1.0)
    bmesh.ops.scale(bm, vec=scale, verts=bm.verts)
    bmesh.ops.translate(bm, vec=center, verts=bm.verts)
    return mesh_from_bm(name, bm)


def cylinder(name, center, radius, depth, axis='Z', seg=24, cap_taper=0.0):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=seg, radius1=radius, radius2=radius * (1 - cap_taper), depth=depth)
    if axis == 'X':
        bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=Matrix.Rotation(math.pi / 2, 3, 'Y'), verts=bm.verts)
    elif axis == 'Y':
        bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=Matrix.Rotation(math.pi / 2, 3, 'X'), verts=bm.verts)
    bmesh.ops.translate(bm, vec=center, verts=bm.verts)
    return mesh_from_bm(name, bm)


def normalize_all(obj):
    bpy.ops.object.select_all(action='DESELECT')
    obj.select_set(True)
    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.vertex_group_clean(group_select_mode='ALL', limit=0.001)
    bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4)
    bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False)


def unweighted(obj):
    return sum(1 for v in obj.data.vertices if sum(g.weight for g in v.groups) < 0.999)
