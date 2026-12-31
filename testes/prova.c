/* provoca as duas esperas em cruz do VEGAS e confere se a ntdll as desfaz */
#include <windows.h>
#include <stdio.h>
#include <string.h>
struct projeto { char pad0[0x20]; CRITICAL_SECTION cs; LONG fila; struct { LONG tid, n; } leitor[16]; LONG escritor, rec; char fim[0x40]; };
_Static_assert(offsetof(struct projeto,fila)==0x48 && offsetof(struct projeto,leitor)==0x4c && offsetof(struct projeto,escritor)==0xcc && offsetof(struct projeto,rec)==0xd0,"leiaute");
extern int laco_a(struct projeto*,int,int), laco_b(struct projeto*,int,int), laco_c(struct projeto*,int,int), laco_d(struct projeto*,int,int);
/* mesmo fim de laco do vegas230.exe: Leave; lock dec [reg+48h]; mov ecx; Sleep; dec; jg */
#define CORPO(NOME,LK,ANTES,DEPOIS,CONTA_INI,CONTA) \
"  .globl " NOME "\n  .def " NOME "; .scl 2; .type 32; .endef\n  .seh_proc " NOME "\n" NOME ":\n" \
"  push rbx\n  .seh_pushreg rbx\n  push rsi\n  .seh_pushreg rsi\n  push rdi\n  .seh_pushreg rdi\n  push r12\n  .seh_pushreg r12\n  push r13\n  .seh_pushreg r13\n  push r14\n  .seh_pushreg r14\n  push r15\n  .seh_pushreg r15\n" \
"  sub rsp,0x60\n  .seh_stackalloc 0x60\n  .seh_endprologue\n" \
"  mov " LK ",rcx\n" CONTA_INI "  mov r13d,r8d\n  mov rdi,0x1234567\n" \
"1: lock inc dword ptr [" LK "+0x48]\n  lea rcx,[" LK "+0x20]\n  call qword ptr [rip+__imp_EnterCriticalSection]\n" \
"  cmp dword ptr [" LK "+0xd0],0\n  je 2f\n" \
"  lea rcx,[" LK "+0x20]\n  call qword ptr [rip+__imp_LeaveCriticalSection]\n" \
ANTES "  lock dec dword ptr [" LK "+0x48]\n" DEPOIS "  call qword ptr [rip+__imp_Sleep]\n" CONTA \
"  mov eax,1\n  jmp 3f\n" \
"2: lea rcx,[" LK "+0x20]\n  call qword ptr [rip+__imp_LeaveCriticalSection]\n  lock dec dword ptr [" LK "+0x48]\n  xor eax,eax\n" \
"3: cmp rdi,0x1234567\n  je 4f\n  mov eax,99\n4: add rsp,0x60\n  pop r15\n  pop r14\n  pop r13\n  pop r12\n  pop rdi\n  pop rsi\n  pop rbx\n  ret\n  .seh_endproc\n"
asm(".intel_syntax noprefix\n.text\n"
CORPO("laco_a","rsi","","  mov ecx,r13d\n","  mov r15d,edx\n","  dec r15d\n  test r15d,r15d\n  jg 1b\n")
CORPO("laco_b","r12","","  mov ecx,r13d\n","  mov ebx,edx\n","  dec ebx\n  test ebx,ebx\n  jg 1b\n")
CORPO("laco_c","r14","","  mov ecx,r13d\n","  mov dword ptr [rsp+0x50],edx\n","  mov eax,dword ptr [rsp+0x50]\n  dec eax\n  mov dword ptr [rsp+0x50],eax\n  test eax,eax\n  jg 1b\n")
CORPO("laco_d","rsi","  mov ecx,dword ptr [rsp+0x58]\n","","  mov r12d,edx\n  mov dword ptr [rsp+0x58],r8d\n","  dec r12d\n  test r12d,r12d\n  jg 1b\n")
".att_syntax prefix\n");
static struct projeto P; static CRITICAL_SECTION X; static HANDLE pronto; static int ruim;
typedef int (*laco)(struct projeto*,int,int);
static void diz(const char*n,int ok,DWORD ms,int r){ printf("%-46s %s  %lu ms (retorno %d)\n",n,ok?"OK":"FALHOU",ms,r); if(!ok) ruim++; fflush(stdout); }
static int ret; static DWORD dur;
static DWORD WINAPI efeito(void*a){ DWORD t; EnterCriticalSection(&X); SetEvent(pronto); Sleep(50); t=GetTickCount(); ret=((laco)a)(&P,800,10); dur=GetTickCount()-t; LeaveCriticalSection(&X); return 0; }
static void cruz(const char*n,laco f){ HANDLE h; DWORD t=GetTickCount(); ResetEvent(pronto); P.escritor=GetCurrentThreadId(); P.rec=1; h=CreateThread(0,0,efeito,f,0,0); WaitForSingleObject(pronto,INFINITE);
  EnterCriticalSection(&X); LeaveCriticalSection(&X); t=GetTickCount()-t; P.rec=0; P.escritor=0; WaitForSingleObject(h,INFINITE); diz(n,ret==1&&dur<2000&&P.fila==0,t,ret); }
static DWORD WINAPI outro(void*a){ EnterCriticalSection(a); Sleep(1500); LeaveCriticalSection(a); return 0; }
static DWORD WINAPI quer(void*a){ EnterCriticalSection(a); LeaveCriticalSection(a); return 0; }
typedef int (*mf)(void*); static mf trava,solta; static void (*inicia)(void*,int); static char M[0x50] __attribute__((aligned(16))); static CRITICAL_SECTION pool; static int passou; static volatile LONG dentro;
static DWORD WINAPI desenho(void*a){ DWORD t; EnterCriticalSection(&pool); SetEvent(pronto); Sleep(50); t=GetTickCount(); trava(M); dur=GetTickCount()-t; dentro=1; solta(M); LeaveCriticalSection(&pool); return 0; }
static DWORD WINAPI so_trava(void*a){ DWORD t=GetTickCount(); SetEvent(pronto); trava(M); dur=GetTickCount()-t; dentro=1; solta(M); return 0; }
int main(void){ HANDLE h,k,m; DWORD t; CRITICAL_SECTION Y; pronto=CreateEventA(0,1,0,0); InitializeCriticalSection(&P.cs); InitializeCriticalSection(&X); InitializeCriticalSection(&Y); InitializeCriticalSection(&pool);
  cruz("projeto em cruz, contador em registrador",laco_a); cruz("projeto em cruz, tranca em r12",laco_b); cruz("projeto em cruz, contador na memoria",laco_c); cruz("projeto em cruz, prazo lido antes da fila",laco_d);
  /* nao pode agir: dono do projeto so esta ocupado, com outra thread presa em outra secao */
  h=CreateThread(0,0,outro,&Y,0,0); Sleep(50); k=CreateThread(0,0,quer,&Y,0,0); ResetEvent(pronto); P.escritor=GetCurrentThreadId(); P.rec=1; t=GetTickCount();
  { HANDLE e=CreateThread(0,0,efeito,laco_a,0,0); Sleep(1200); P.rec=0; P.escritor=0; WaitForSingleObject(e,INFINITE); diz("sem cruz: espera normal ate soltarem",ret==0&&dur>1000&&dur<1500,dur,ret); }
  WaitForSingleObject(h,INFINITE); WaitForSingleObject(k,INFINITE);
  m=LoadLibraryA("msvcp140.dll"); inicia=(void*)GetProcAddress(m,"_Mtx_init_in_situ"); trava=(void*)GetProcAddress(m,"_Mtx_lock"); solta=(void*)GetProcAddress(m,"_Mtx_unlock");
  if(!inicia||!trava||!solta){ puts("sem msvcp140 da Microsoft"); return 9; }
  inicia(M,0x102); trava(M); ResetEvent(pronto); h=CreateThread(0,0,desenho,0,0,0); WaitForSingleObject(pronto,INFINITE); t=GetTickCount(); EnterCriticalSection(&pool); t=GetTickCount()-t; LeaveCriticalSection(&pool);
  trava(M); solta(M); /* a dona ainda entra de novo */ WaitForSingleObject(h,INFINITE); diz("placa e imagens em cruz",dentro==1&&dur<2000&&*(LONG*)(M+0x4c)==1&&*(LONG*)(M+0x48)==(LONG)GetCurrentThreadId(),t,*(LONG*)(M+0x4c));
  /* nao pode agir: dona da placa so esta ocupada, com outra thread presa em outra secao */
  dentro=0; ResetEvent(pronto); h=CreateThread(0,0,outro,&Y,0,0); Sleep(50); k=CreateThread(0,0,quer,&Y,0,0); m=CreateThread(0,0,so_trava,0,0,0); WaitForSingleObject(pronto,INFINITE); Sleep(1200); passou=dentro; solta(M); WaitForSingleObject(m,INFINITE); diz("sem cruz: espera a placa ser solta",!passou&&dentro&&dur>1000&&dur<1500,dur,passou);
  WaitForSingleObject(h,INFINITE); WaitForSingleObject(k,INFINITE); t=GetTickCount(); trava(M); solta(M); diz("tranca inteira depois de tudo",*(LONG*)(M+0x4c)==0&&*(short*)(M+0x10)==0&&*(short*)(M+0x12)==0,GetTickCount()-t,*(LONG*)(M+0x4c));
  printf("FIM ruins %d\n",ruim); return ruim; }
