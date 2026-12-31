/*
 * Copyright (C) 2026 Sveinar Søpler
 *
 * This library is free software; you can redistribute it and/or
 * modify it under the terms of the GNU Lesser General Public
 * License as published by the Free Software Foundation; either
 * version 2.1 of the License, or (at your option) any later version.
 *
 * This library is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
 * Lesser General Public License for more details.
 *
 * You should have received a copy of the GNU Lesser General Public
 * License along with this library; if not, write to the Free Software
 * Foundation, Inc., 51 Franklin St, Fifth Floor, Boston, MA 02110-1301, USA
 */

#define COBJMACROS
#include <stdlib.h>
#include <string.h>
#include "initguid.h"

#include "config.h"

#include <pthread.h>

#include "wine/debug.h"
#include "cuda.h"
#include "nvcuda.h"
#include "nvcuda_d3d.h"
#include "d3d9.h"
#include "d3d11.h"
#include "d3d10.h"
#include "dxgi.h"
#include "function_mappings.h"

WINE_DEFAULT_DEBUG_CHANNEL(nvcuda);

extern CUresult WINAPI wine_cuArray3DCreate_v2(CUarray *, const CUDA_ARRAY3D_DESCRIPTOR *);
extern CUresult WINAPI wine_cuArrayDestroy(CUarray);
extern CUresult WINAPI wine_cuMemcpy2D_v2(const CUDA_MEMCPY2D *);
extern CUresult WINAPI wine_cuMemAlloc_v2(CUdeviceptr *, size_t);
extern CUresult WINAPI wine_cuMemFree_v2(CUdeviceptr);
extern CUresult WINAPI wine_cuCtxSynchronize(void);

/*
 * Direct3D emulated functions
 */

/*
 * Direct3D 9
 */

CUresult WINAPI wine_cuD3D9CtxCreate(CUcontext *pCtx, CUdevice_v1 *pCudaDevice, unsigned int Flags, IDirect3DDevice9 *pD3DDevice)
{
    CUresult ret;
    CUdevice dev;

    FIXME("(%p, %p, %u, %p) - semi-stub\n", pCtx, pCudaDevice, Flags, pD3DDevice);

    ret = wine_cuDeviceGet(&dev, 0);
    if (ret) return ret;

    ret = wine_cuCtxCreate(pCtx, Flags, dev);
    if (ret) return ret;

    if (pCudaDevice)
        *pCudaDevice = dev;

    return CUDA_SUCCESS;
}

CUresult WINAPI wine_cuD3D9CtxCreate_v2(CUcontext *pCtx, CUdevice_v1 *pCudaDevice, unsigned int Flags, IDirect3DDevice9 *pD3DDevice)
{
    CUresult ret;
    CUdevice dev;

    FIXME("(%p, %p, %u, %p) - semi-stub\n", pCtx, pCudaDevice, Flags, pD3DDevice);

    ret = wine_cuDeviceGet(&dev, 0);
    if (ret) return ret;

    ret = wine_cuCtxCreate(pCtx, Flags, dev);
    if (ret) return ret;

    if (pCudaDevice)
        *pCudaDevice = dev;

    return CUDA_SUCCESS;
}

CUresult WINAPI wine_cuD3D9GetDevice(CUdevice_v1 *pCudaDevice, const char *pszAdapterName)
{
    FIXME("(%p, %s) - semi-stub\n", pCudaDevice, pszAdapterName);
    return wine_cuDeviceGet(pCudaDevice, 0);
}

CUresult WINAPI wine_cuD3D9GetDevices(unsigned int *pCudaDeviceCount, CUdevice_v1 *pCudaDevices, unsigned int cudaDeviceCount, IDirect3DDevice9 *pD3D9Device, CUd3d9DeviceList deviceList)
{
    ERR("(%p, %p, %u, %p, %u) - Not supported.\n", pCudaDeviceCount, pCudaDevices, cudaDeviceCount, pD3D9Device, deviceList);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuGraphicsD3D9RegisterResource(CUgraphicsResource *pCudaResource, IDirect3DResource9 *pD3DResource, unsigned int Flags)
{
    FIXME("(%p, %p, %u) - semi-stub\n", pCudaResource, pD3DResource, Flags);
    /* Not able to handle spesific flags at this time */
    if(Flags > 0)
      return CUDA_ERROR_INVALID_VALUE;

    /* pD3DResource is unknown at this time and cannot be "registered" */
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9CtxCreateOnDevice(CUcontext *pCtx, unsigned int flags, IDirect3DDevice9 *pD3DDevice, CUdevice_v1 cudaDevice)
{
    ERR("(%p, %u, %p, %d) - Not supported.\n", pCtx, flags, pD3DDevice, cudaDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9GetDirect3DDevice(IDirect3DDevice9 **ppD3DDevice)
{
    ERR("(%p) - Not supported.\n", ppD3DDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9RegisterResource(IDirect3DResource9 *pResource, unsigned int Flags)
{
    ERR("(%p, %u) - Not supported.\n", pResource, Flags);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9UnregisterResource(IDirect3DResource9 *pResource)
{
    ERR("(%p) - Not supported.\n", pResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9MapResources(unsigned int count, IDirect3DResource9 **ppResource)
{
    ERR("(%u, %p) - Not supported.\n", count, ppResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9UnmapResources(unsigned int count, IDirect3DResource9 **ppResource)
{
    ERR("(%u, %p) - Not supported.\n", count, ppResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceSetMapFlags(IDirect3DResource9 *pResource, unsigned int Flags)
{
    ERR("(%p, %u) - Not supported.\n", pResource, Flags);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetSurfaceDimensions(unsigned int *pWidth, unsigned int *pHeight, unsigned int *pDepth, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %p, %p, %u, %u) - Not supported.\n", pWidth, pHeight, pDepth, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetSurfaceDimensions_v2(size_t *pWidth, size_t *pHeight, size_t *pDepth, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %p, %p, %u, %u) - Not supported.\n", pWidth, pHeight, pDepth, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedArray(CUarray *pArray, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %u, %u) - Not supported.\n", pArray, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedPointer(CUdeviceptr_v1 *pDevPtr, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %u, %u) - Not supported.\n", pDevPtr, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedPointer_v2(CUdeviceptr_v2 *pDevPtr, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %u, %u) - Not supported.\n", pDevPtr, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedSize(unsigned int *pSize, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %u, %u) - Not supported.\n", pSize, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedSize_v2(size_t *pSize, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %u, %u) - Not supported.\n", pSize, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedPitch(unsigned int *pPitch, unsigned int *pPitchSlice, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %p, %u, %u) - Not supported.\n", pPitch, pPitchSlice, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9ResourceGetMappedPitch_v2(size_t *pPitch, size_t *pPitchSlice, IDirect3DResource9 *pResource, unsigned int Face, unsigned int Level)
{
    ERR("(%p, %p, %p, %u, %u) - Not supported.\n", pPitch, pPitchSlice, pResource, Face, Level);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9Begin(IDirect3DDevice9 *pDevice)
{
    ERR("(%p) - Not supported.\n", pDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9End(void)
{
    FIXME("Stub\n");
    return CUDA_SUCCESS;
}

CUresult WINAPI wine_cuD3D9RegisterVertexBuffer(IDirect3DVertexBuffer9 *pVB)
{
    ERR("(%p) - Not supported.\n", pVB);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9MapVertexBuffer(CUdeviceptr_v1 *pDevPtr, unsigned int *pSize, IDirect3DVertexBuffer9 *pVB)
{
    ERR("(%p, %p, %p) - Not supported.\n", pDevPtr, pSize, pVB);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9MapVertexBuffer_v2(CUdeviceptr_v2 *pDevPtr, size_t *pSize, IDirect3DVertexBuffer9 *pVB)
{
    ERR("(%p, %p, %p) - Not supported.\n", pDevPtr, pSize, pVB);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9UnmapVertexBuffer(IDirect3DVertexBuffer9 *pVB)
{
    ERR("(%p) - Not supported.\n", pVB);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D9UnregisterVertexBuffer(IDirect3DVertexBuffer9 *pVB)
{
    ERR("(%p) - Not supported.\n", pVB);
    return CUDA_ERROR_NOT_SUPPORTED;
}

/*
 * Direct3D 10
 */

CUresult WINAPI wine_cuD3D10GetDevice(CUdevice *pCudaDevice, IDXGIAdapter *pAdapter)
{
    DXGI_ADAPTER_DESC desc;
    CUdevice device;
    CUresult ret;
    LUID cuda_luid;
    unsigned int node_mask;
    int count, i;
    const char *errName = NULL;

    TRACE("(%p, %p)\n", pCudaDevice, pAdapter);

    if (!pCudaDevice || !pAdapter)
        return CUDA_ERROR_INVALID_VALUE;

    if (FAILED(IDXGIAdapter_GetDesc(pAdapter, &desc)))
    {
        ERR("IDXGIAdapter_GetDesc failed.\n");
        return CUDA_ERROR_INVALID_VALUE;
    }

    if ((ret = wine_cuDeviceGetCount(&count)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("cuDeviceGetCount failed: %d - %s\n", ret, errName);
        return ret;
    }

    TRACE("DXGI adapter LUID: %02x%02x%02x%02x-%02x%02x%02x%02x, CUDA device count: %d\n",
                (unsigned char)((char *)&desc.AdapterLuid)[0], (unsigned char)((char *)&desc.AdapterLuid)[1], (unsigned char)((char *)&desc.AdapterLuid)[2], (unsigned char)((char *)&desc.AdapterLuid)[3],
                (unsigned char)((char *)&desc.AdapterLuid)[4], (unsigned char)((char *)&desc.AdapterLuid)[5], (unsigned char)((char *)&desc.AdapterLuid)[6], (unsigned char)((char *)&desc.AdapterLuid)[7], count);

    for (i = 0; i < count; ++i)
    {
        if ((ret = wine_cuDeviceGet(&device, i)))
        {
            pcuGetErrorName(ret, &errName);
            TRACE("cuDeviceGet failed for ordinal %d: %d - %s\n", i, ret, errName);
            continue;
        }

        if ((ret = wine_cuDeviceGetLuid((char *)&cuda_luid, &node_mask, device)))
        {
            pcuGetErrorName(ret, &errName);
            TRACE("cuDeviceGetLuid failed for ordinal %d: %d - %s\n", i, ret, errName);
            continue;
        }

        if (memcmp(&desc.AdapterLuid, &cuda_luid, sizeof(LUID)) == 0)
        {
            *pCudaDevice = device;

            TRACE("Matched DXGI adapter to CUDA device %d\n", i);
            return CUDA_SUCCESS;
        }
    }

    ERR("No CUDA device matches the DXGI adapter LUID\n");
    return CUDA_ERROR_NO_DEVICE;
}

CUresult WINAPI wine_cuGraphicsD3D10RegisterResource(CUgraphicsResource *pCudaResource, ID3D10Resource *pD3DResource, unsigned int Flags)
{
    ERR("(%p, %p, %u) - Not supported\n", pCudaResource, pD3DResource, Flags);
    /* Not able to handle spesific flags at this time */
    if(Flags > 0)
      return CUDA_ERROR_INVALID_VALUE;

    /* pD3DResource is unknown at this time and cannot be "registered" */
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10GetDevices(unsigned int *pCudaDeviceCount, CUdevice_v1 *pCudaDevices, unsigned int cudaDeviceCount, ID3D10Device *pD3D10Device, CUd3d10DeviceList deviceList)
{
    ERR("(%p, %p, %u, %p, %u) - Not supported.\n", pCudaDeviceCount, pCudaDevices, cudaDeviceCount, pD3D10Device, deviceList);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10CtxCreate(CUcontext *pCtx, CUdevice_v1 *pCudaDevice, unsigned int Flags, ID3D10Device *pD3DDevice)
{
    ERR("(%p, %p, %u, %p) - Not supported\n", pCtx, pCudaDevice, Flags, pD3DDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10CtxCreate_v2(CUcontext *pCtx, CUdevice_v1 *pCudaDevice, unsigned int Flags, ID3D10Device *pD3DDevice)
{
    ERR("(%p, %p, %u, %p) - Not supported\n", pCtx, pCudaDevice, Flags, pD3DDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10CtxCreateOnDevice(CUcontext *pCtx, unsigned int flags, ID3D10Device *pD3DDevice, CUdevice_v1 cudaDevice)
{
    ERR("(%p, %u, %p, %d) - Not supported.\n", pCtx, flags, pD3DDevice, cudaDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10GetDirect3DDevice(ID3D10Device **ppD3DDevice)
{
    ERR("(%p) - Not supported.\n", ppD3DDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10RegisterResource(ID3D10Resource *pResource, unsigned int Flags)
{
    ERR("(%p, %u) - Not supported.\n", pResource, Flags);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10UnregisterResource(ID3D10Resource *pResource)
{
    ERR("(%p) - Not supported.\n", pResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10MapResources(unsigned int count, ID3D10Resource **ppResources)
{
    ERR("(%u, %p) - Not supported.\n", count, ppResources);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10UnmapResources(unsigned int count, ID3D10Resource **ppResources)
{
    ERR("(%u, %p) - Not supported.\n", count, ppResources);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceSetMapFlags(ID3D10Resource *pResource, unsigned int Flags)
{
    ERR("(%p, %u) Not supported.\n", pResource, Flags);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedArray(CUarray *pArray, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %u) - Not supported.\n", pArray, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedPointer(CUdeviceptr_v1 *pDevPtr, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %u) - Not supported.\n", pDevPtr, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedPointer_v2(CUdeviceptr_v2 *pDevPtr, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %u) - Not supported.\n", pDevPtr, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedSize(unsigned int *pSize, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %u) - Not supported.\n", pSize, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedSize_v2(size_t *pSize, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %u) - Not supported.\n", pSize, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedPitch(unsigned int *pPitch, unsigned int *pPitchSlice, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %p, %u) - Not supported.\n", pPitch, pPitchSlice, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetMappedPitch_v2(size_t *pPitch, size_t *pPitchSlice, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %p, %u) - Not supported.\n", pPitch, pPitchSlice, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetSurfaceDimensions(unsigned int *pWidth, unsigned int *pHeight, unsigned int *pDepth, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %p, %p, %u) - Not supported.\n", pWidth, pHeight, pDepth, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D10ResourceGetSurfaceDimensions_v2(size_t *pWidth, size_t *pHeight, size_t *pDepth, ID3D10Resource *pResource, unsigned int SubResource)
{
    ERR("(%p, %p, %p, %p, %u) - Not supported.\n", pWidth, pHeight, pDepth, pResource, SubResource);
    return CUDA_ERROR_NOT_SUPPORTED;
}

/*
 * Direct3D 11
 */


CUresult WINAPI wine_cuD3D11GetDevice(CUdevice_v1 *pCudaDevice, IDXGIAdapter *pAdapter)
{
    DXGI_ADAPTER_DESC desc;
    CUdevice device;
    CUresult ret;
    LUID cuda_luid;
    unsigned int node_mask;
    int count, i;
    const char *errName = NULL;

    TRACE("(%p, %p)\n", pCudaDevice, pAdapter);

    if (!pCudaDevice || !pAdapter)
        return CUDA_ERROR_INVALID_VALUE;

    if (FAILED(IDXGIAdapter_GetDesc(pAdapter, &desc)))
    {
        ERR("IDXGIAdapter_GetDesc failed.\n");
        return CUDA_ERROR_INVALID_VALUE;
    }

    if ((ret = wine_cuDeviceGetCount(&count)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("cuDeviceGetCount failed: %d - %s\n", ret, errName);
        return ret;
    }

    TRACE("DXGI adapter LUID: %02x%02x%02x%02x-%02x%02x%02x%02x, CUDA device count: %d\n",
                (unsigned char)((char *)&desc.AdapterLuid)[0], (unsigned char)((char *)&desc.AdapterLuid)[1], (unsigned char)((char *)&desc.AdapterLuid)[2], (unsigned char)((char *)&desc.AdapterLuid)[3],
                (unsigned char)((char *)&desc.AdapterLuid)[4], (unsigned char)((char *)&desc.AdapterLuid)[5], (unsigned char)((char *)&desc.AdapterLuid)[6], (unsigned char)((char *)&desc.AdapterLuid)[7], count);

    for (i = 0; i < count; ++i)
    {
        if ((ret = wine_cuDeviceGet(&device, i)))
        {
            pcuGetErrorName(ret, &errName);
            TRACE("cuDeviceGet failed for ordinal %d: %d - %s\n", i, ret, errName);
            continue;
        }

        if ((ret = wine_cuDeviceGetLuid((char *)&cuda_luid, &node_mask, device)))
        {
            pcuGetErrorName(ret, &errName);
            TRACE("cuDeviceGetLuid failed for ordinal %d: %d - %s\n", i, ret, errName);
            continue;
        }

        if (memcmp(&desc.AdapterLuid, &cuda_luid, sizeof(LUID)) == 0)
        {
            *pCudaDevice = device;

            TRACE("Matched DXGI adapter to CUDA device %d\n", i);
            return CUDA_SUCCESS;
        }
    }

    ERR("No CUDA device matches the DXGI adapter LUID\n");
    return CUDA_ERROR_NO_DEVICE;
}


/* D3D11 textures and buffers cannot be handed to the Linux driver directly, so give the
 * application a CUDA array (or buffer) of its own and copy between the two on map/unmap. */
#define FAKE_MAGIC 0x44334431

struct fake_resource
{
    unsigned int magic, flags, width, height, bpp;
    ID3D11Resource *res, *staging;
    ID3D11DeviceContext *ctx;
    CUarray array;
    CUdeviceptr ptr;
    struct fake_resource *next;
};

static struct fake_resource *fakes;
static pthread_mutex_t fake_lock = PTHREAD_MUTEX_INITIALIZER;

struct fake_resource *fake_from_handle(CUgraphicsResource handle)
{
    struct fake_resource *r;

    pthread_mutex_lock(&fake_lock);
    for (r = fakes; r; r = r->next) if ((void *)r == (void *)handle) break;
    pthread_mutex_unlock(&fake_lock);
    return r;
}

static BOOL cuda_format(DXGI_FORMAT dxgi, unsigned int *format, unsigned int *channels, unsigned int *bpp)
{
    switch (dxgi)
    {
#define F(f, c, b) *format = f; *channels = c; *bpp = b; return TRUE
    case DXGI_FORMAT_R8_UNORM: case DXGI_FORMAT_R8_UINT: case DXGI_FORMAT_R8_TYPELESS: F(1, 1, 1);
    case DXGI_FORMAT_R8G8_UNORM: case DXGI_FORMAT_R8G8_UINT: case DXGI_FORMAT_R8G8_TYPELESS: F(1, 2, 2);
    case DXGI_FORMAT_R16_UNORM: case DXGI_FORMAT_R16_UINT: case DXGI_FORMAT_R16_TYPELESS: F(2, 1, 2);
    case DXGI_FORMAT_R16G16_UNORM: case DXGI_FORMAT_R16G16_UINT: case DXGI_FORMAT_R16G16_TYPELESS: F(2, 2, 4);
    case DXGI_FORMAT_R8G8B8A8_UNORM: case DXGI_FORMAT_R8G8B8A8_UINT: case DXGI_FORMAT_R8G8B8A8_TYPELESS:
    case DXGI_FORMAT_R8G8B8A8_UNORM_SRGB: case DXGI_FORMAT_B8G8R8A8_UNORM: case DXGI_FORMAT_B8G8R8A8_TYPELESS:
    case DXGI_FORMAT_B8G8R8A8_UNORM_SRGB: F(1, 4, 4);
    case DXGI_FORMAT_R16G16B16A16_UNORM: case DXGI_FORMAT_R16G16B16A16_UINT: F(2, 4, 8);
    case DXGI_FORMAT_R16G16B16A16_FLOAT: F(0x10, 4, 8);
    case DXGI_FORMAT_R32_FLOAT: F(0x20, 1, 4);
    case DXGI_FORMAT_R32G32B32A32_FLOAT: F(0x20, 4, 16);
#undef F
    default: return FALSE;
    }
}

CUresult WINAPI wine_cuGraphicsD3D11RegisterResource(CUgraphicsResource *pCudaResource, ID3D11Resource *pD3DResource, unsigned int Flags)
{
    struct fake_resource *r;
    D3D11_RESOURCE_DIMENSION dim;
    ID3D11Device *device = NULL;
    ID3D10Multithread *mt;
    CUresult ret = CUDA_SUCCESS;
    HRESULT hr;

    if (!pCudaResource || !pD3DResource) return CUDA_ERROR_INVALID_VALUE;
    if (!(r = calloc(1, sizeof(*r)))) return CUDA_ERROR_OUT_OF_MEMORY;
    r->magic = FAKE_MAGIC;
    r->flags = Flags & 3;
    r->res = pD3DResource;
    ID3D11Resource_GetType(pD3DResource, &dim);
    ID3D11Resource_GetDevice(pD3DResource, &device);

    if (dim == D3D11_RESOURCE_DIMENSION_TEXTURE2D)
    {
        CUDA_ARRAY3D_DESCRIPTOR ad = {0};
        D3D11_TEXTURE2D_DESC desc;
        unsigned int format, channels;

        ID3D11Texture2D_GetDesc((ID3D11Texture2D *)pD3DResource, &desc);
        TRACE("(%p, %p, %u) texture %ux%u format %u\n", pCudaResource, pD3DResource, Flags, desc.Width, desc.Height, desc.Format);
        if (!cuda_format(desc.Format, &format, &channels, &r->bpp) || desc.ArraySize > 1 || desc.MipLevels > 1 || desc.SampleDesc.Count > 1)
        {
            ERR("texture format %u, %u layers, %u levels not supported\n", desc.Format, desc.ArraySize, desc.MipLevels);
            ret = CUDA_ERROR_NOT_SUPPORTED;
            goto fail;
        }
        r->width = desc.Width;
        r->height = desc.Height;
        desc.Usage = D3D11_USAGE_STAGING; desc.BindFlags = 0; desc.MiscFlags = 0;
        desc.CPUAccessFlags = D3D11_CPU_ACCESS_READ | D3D11_CPU_ACCESS_WRITE;
        hr = ID3D11Device_CreateTexture2D(device, &desc, NULL, (ID3D11Texture2D **)&r->staging);
        if (FAILED(hr)) { ret = CUDA_ERROR_UNKNOWN; goto fail; }
        ad.Width = r->width; ad.Height = r->height; ad.Format = format; ad.NumChannels = channels;
        ad.Flags = 2; /* CUDA_ARRAY3D_SURFACE_LDST */
        if ((ret = wine_cuArray3DCreate_v2(&r->array, &ad))) goto fail;
    }
    else if (dim == D3D11_RESOURCE_DIMENSION_BUFFER)
    {
        D3D11_BUFFER_DESC desc;

        ID3D11Buffer_GetDesc((ID3D11Buffer *)pD3DResource, &desc);
        TRACE("(%p, %p, %u) buffer %u bytes\n", pCudaResource, pD3DResource, Flags, desc.ByteWidth);
        r->width = desc.ByteWidth;
        r->height = r->bpp = 1;
        desc.Usage = D3D11_USAGE_STAGING; desc.BindFlags = 0; desc.MiscFlags = 0; desc.StructureByteStride = 0;
        desc.CPUAccessFlags = D3D11_CPU_ACCESS_READ | D3D11_CPU_ACCESS_WRITE;
        hr = ID3D11Device_CreateBuffer(device, &desc, NULL, (ID3D11Buffer **)&r->staging);
        if (FAILED(hr)) { ret = CUDA_ERROR_UNKNOWN; goto fail; }
        if ((ret = wine_cuMemAlloc_v2(&r->ptr, r->width))) goto fail;
    }
    else
    {
        ERR("resource type %d not supported\n", dim);
        ret = CUDA_ERROR_NOT_SUPPORTED;
        goto fail;
    }

    ID3D11Resource_AddRef(pD3DResource);
    ID3D11Device_GetImmediateContext(device, &r->ctx);
    if (SUCCEEDED(ID3D11DeviceContext_QueryInterface(r->ctx, &IID_ID3D10Multithread, (void **)&mt)))
    {
        ID3D10Multithread_SetMultithreadProtected(mt, TRUE);
        ID3D10Multithread_Release(mt);
    }
    ID3D11Device_Release(device);
    pthread_mutex_lock(&fake_lock);
    r->next = fakes; fakes = r;
    pthread_mutex_unlock(&fake_lock);
    *pCudaResource = (CUgraphicsResource)r;
    return CUDA_SUCCESS;

fail:
    WARN("failed, error %d\n", ret);
    if (r->staging) ID3D11Resource_Release(r->staging);
    if (device) ID3D11Device_Release(device);
    free(r);
    return ret;
}

static CUresult fake_copy(struct fake_resource *r, BOOL to_cuda)
{
    D3D11_MAPPED_SUBRESOURCE map;
    CUDA_MEMCPY2D c;
    CUresult ret;

    memset(&c, 0, sizeof(c));
    if (to_cuda) ID3D11DeviceContext_CopyResource(r->ctx, r->staging, r->res);
    if (FAILED(ID3D11DeviceContext_Map(r->ctx, r->staging, 0, to_cuda ? D3D11_MAP_READ : D3D11_MAP_WRITE, 0, &map)))
        return CUDA_ERROR_UNKNOWN;
    c.WidthInBytes = (size_t)r->width * r->bpp;
    c.Height = r->height;
    if (to_cuda)
    {
        c.srcMemoryType = 1; c.srcHost = map.pData; c.srcPitch = r->height > 1 ? map.RowPitch : c.WidthInBytes;
        if (r->array) { c.dstMemoryType = 3; c.dstArray = r->array; }
        else { c.dstMemoryType = 2; c.dstDevice = r->ptr; c.dstPitch = c.WidthInBytes; }
    }
    else
    {
        c.dstMemoryType = 1; c.dstHost = map.pData; c.dstPitch = r->height > 1 ? map.RowPitch : c.WidthInBytes;
        if (r->array) { c.srcMemoryType = 3; c.srcArray = r->array; }
        else { c.srcMemoryType = 2; c.srcDevice = r->ptr; c.srcPitch = c.WidthInBytes; }
    }
    ret = wine_cuMemcpy2D_v2(&c);
    ID3D11DeviceContext_Unmap(r->ctx, r->staging, 0);
    if (!ret && !to_cuda) ID3D11DeviceContext_CopyResource(r->ctx, r->res, r->staging);
    if (ret) WARN("copy failed, error %d\n", ret);
    return ret;
}

CUresult fake_map(struct fake_resource *r)
{
    return (r->flags & 2) ? CUDA_SUCCESS : fake_copy(r, TRUE);
}

CUresult fake_unmap(struct fake_resource *r, CUstream stream)
{
    if (r->flags & 1) return CUDA_SUCCESS;
    /* the application may still have work queued for this resource */
    wine_cuCtxSynchronize();
    return fake_copy(r, FALSE);
}

void fake_set_flags(struct fake_resource *r, unsigned int flags) { r->flags = flags & 3; }

CUresult fake_array(struct fake_resource *r, CUarray *array)
{
    if (!r->array) return CUDA_ERROR_INVALID_VALUE;
    *array = r->array;
    return CUDA_SUCCESS;
}

CUresult fake_pointer(struct fake_resource *r, CUdeviceptr *ptr, size_t *size)
{
    if (r->array) return CUDA_ERROR_INVALID_VALUE;
    if (ptr) *ptr = r->ptr;
    if (size) *size = r->width;
    return CUDA_SUCCESS;
}

CUresult fake_unregister(struct fake_resource *r)
{
    struct fake_resource **p;

    pthread_mutex_lock(&fake_lock);
    for (p = &fakes; *p; p = &(*p)->next) if (*p == r) { *p = r->next; break; }
    pthread_mutex_unlock(&fake_lock);
    if (r->array) wine_cuArrayDestroy(r->array);
    else wine_cuMemFree_v2(r->ptr);
    ID3D11Resource_Release(r->res);
    ID3D11Resource_Release(r->staging);
    ID3D11DeviceContext_Release(r->ctx);
    free(r);
    return CUDA_SUCCESS;
}

CUresult WINAPI wine_cuD3D11CtxCreate(CUcontext* pCtx, CUdevice* pCudaDevice, unsigned int Flags, ID3D11Device* pD3DDevice)
{
    FIXME("(%p, %p, %u, %p) - semi-stub\n", pCtx, pCudaDevice, Flags, pD3DDevice);
    /* Create a cuda context on the device - This will NOT actually be registered to the D3D11 device. */
    CUresult ret;
    const char *errName = NULL;

    if ((ret = wine_cuDeviceGet(pCudaDevice, 0)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("Failed to get CUDA device, error: %d - %s\n", ret, errName);
        return ret;
    }

    if ((ret = wine_cuCtxCreate(pCtx, Flags, *pCudaDevice)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("Failed to create cuda context, error: %d - %s\n", ret, errName);
    }
    return ret;
}

CUresult WINAPI wine_cuD3D11CtxCreate_v2(CUcontext* pCtx, CUdevice* pCudaDevice, unsigned int Flags, ID3D11Device* pD3DDevice)
{
    FIXME("(%p, %p, %u, %p) - semi-stub\n", pCtx, pCudaDevice, Flags, pD3DDevice);
    /* Create a cuda context on the device - This will NOT actually be registered to the D3D11 device. */
    CUresult ret;
    const char *errName = NULL;

    if ((ret = wine_cuDeviceGet(pCudaDevice, 0)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("Failed to get CUDA device, error: %d - %s\n", ret, errName);
        return ret;
    }

    if ((ret = wine_cuCtxCreate_v2(pCtx, Flags, *pCudaDevice)))
    {
        pcuGetErrorName(ret, &errName);
        ERR("Failed to create cuda context, error: %d\n", ret);
    }
    return ret;
}

CUresult WINAPI wine_cuD3D11GetDevices(unsigned int *pCudaDeviceCount, CUdevice_v1 *pCudaDevices, unsigned int cudaDeviceCount, ID3D11Device *pD3D11Device, CUd3d11DeviceList deviceList)
{
    ERR("(%p, %p, %u, %p, %u) - Not supported.\n", pCudaDeviceCount, pCudaDevices, cudaDeviceCount, pD3D11Device, deviceList);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D11CtxCreateOnDevice(CUcontext *pCtx, unsigned int flags, ID3D11Device *pD3DDevice, CUdevice_v1 cudaDevice)
{
    ERR("(%p, %u, %p, %d) - Not supported.\n", pCtx, flags, pD3DDevice, cudaDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}

CUresult WINAPI wine_cuD3D11GetDirect3DDevice(ID3D11Device **ppD3DDevice)
{
    ERR("(%p) - Not supported.\n", ppD3DDevice);
    return CUDA_ERROR_NOT_SUPPORTED;
}